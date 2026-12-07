using System.Net.Http.Headers;
using System.Web;
using Caffoa;
using MoreAppBuilder.Implementation.Client;

namespace MoreAppBuilder.Implementation;

public record MoreAppResource(string Id, string Name, long Length, string ContentType) : IResource;

internal static class Resources
{
    private const int PageSize = 50;

    internal static async Task<IResource?> GetResourceAsync(RestClient client, IMoreAppCaching caching, string id,
        bool allowUseCache, CancellationToken cancellationToken)
    {
        if (allowUseCache)
        {
            var cached = await caching.FindResourceByIdAsync(client.CustomerId, id);
            if (cached is not null)
                return cached;
        }

        var resourcesClient = new MoreAppResourcesClient(client.HttpClient);
        Implementation.Model.Resources.Resource resource;
        try
        {
            resource = await resourcesClient.GetResourceAsync(client.CustomerId, id, cancellationToken);
        }
        catch (CaffoaWebClientException e) when (e.StatusCode == 404)
        {
            return null;
        }

        // the single resource endpoint does not return the length, it is only part of the list
        var length = await FindLengthAsync(resourcesClient, client.CustomerId, resource.Name, id, cancellationToken);
        var result = new MoreAppResource(resource.Id, resource.Name, length, resource.ContentType);
        await caching.StoreResourceAsync(client.CustomerId, result);
        return result;
    }

    internal static async Task<byte[]> DownloadResourceAsync(RestClient client, IResource resource,
        CancellationToken cancellationToken)
    {
        var resourcesClient = new MoreAppResourcesClient(client.HttpClient);
        var uri = await resourcesClient.GetResourceUriAsync(client.CustomerId, resource.Id, cancellationToken);
        var query = HttpUtility.ParseQueryString(uri.SecureUri);
        var result = await resourcesClient.DownloadResourceAsync(client.CustomerId,
            query["f"] ?? throw new InvalidOperationException("secureUri does not contain 'f'"),
            query["h"] ?? throw new InvalidOperationException("secureUri does not contain 'h'"),
            long.Parse(query["e"] ?? throw new InvalidOperationException("secureUri does not contain 'e'")),
            cancellationToken);
        await using var stream = result.Stream;
        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream, cancellationToken);
        return memoryStream.ToArray();
    }

    internal static async Task<IReadOnlyList<IResource>> FindResourcesAsync(RestClient client, string search,
        StringComparison comparison, CancellationToken cancellationToken)
    {
        var resourcesClient = new MoreAppResourcesClient(client.HttpClient);
        // the API filter is a case-insensitive partial match, the requested comparison is applied here
        var result = await resourcesClient.GetResourcesPageAsync(client.CustomerId, search, 0, PageSize, cancellationToken);
        return result.Content
            .Where(r => r.Meta?.Name is not null && r.Meta.Name.Contains(search, comparison))
            .Select(r => (IResource)new MoreAppResource(r.Id, r.Meta.Name, r.Length ?? 0, r.Meta.ContentType))
            .ToList();
    }

    private static async Task<long> FindLengthAsync(MoreAppResourcesClient resourcesClient, long customerId,
        string name, string id, CancellationToken cancellationToken)
    {
        for (var page = 0;; page++)
        {
            var result = await resourcesClient.GetResourcesPageAsync(customerId, name, page, PageSize, cancellationToken);
            var match = result.Content.FirstOrDefault(r => r.Id == id);
            if (match is not null)
                return match.Length ?? 0;
            if (result.Last != false || result.Content.Count == 0)
                return 0;
        }
    }

    internal static async Task<IResource> EnsureResourceAsync(RestClient client, IMoreAppCaching caching,
        string fileName, byte[] content, bool shared, bool allowUseCache, CancellationToken cancellationToken)
    {
        var name = Path.GetFileNameWithoutExtension(fileName);
        if (allowUseCache)
        {
            var cached = await caching.FindResourceAsync(client.CustomerId, name, content.LongLength);
            if (cached is not null)
                return cached;
        }

        var resource = await FindOrUploadResourceAsync(client, fileName, content, shared, cancellationToken);
        await caching.StoreResourceAsync(client.CustomerId, resource);
        return resource;
    }

    private static async Task<IResource> FindOrUploadResourceAsync(RestClient client, string fileName, byte[] content,
        bool shared, CancellationToken cancellationToken)
    {
        var name = Path.GetFileNameWithoutExtension(fileName);
        var extension = Path.GetExtension(fileName).TrimStart('.');
        var contentType = ContentTypeFromExtension(extension);
        var resourcesClient = new MoreAppResourcesClient(client.HttpClient);

        var existing = await FindResourceAsync(resourcesClient, client.CustomerId, name, content.LongLength,
            cancellationToken);
        if (existing is not null)
            return existing;

        var fileContent = new ByteArrayContent(content);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        using var payload = new MultipartFormDataContent();
        payload.Add(fileContent, "file", Path.GetFileName(fileName));
        payload.Add(new StringContent(name), "name");
        payload.Add(new StringContent(shared ? "true" : "false"), "shared");
        // the platform always sends PNG, other values (e.g. JPG) are rejected with "Request data not mappable".
        // the stored content type is taken from the file part
        payload.Add(new StringContent("PNG"), "importFormat");

        var uploaded = await resourcesClient.UploadResourceAsync(client.CustomerId, payload, cancellationToken);
        return new MoreAppResource(uploaded.Id, uploaded.Name ?? name, content.LongLength,
            uploaded.ContentType ?? contentType);
    }

    private static async Task<IResource?> FindResourceAsync(MoreAppResourcesClient resourcesClient, long customerId,
        string name, long length, CancellationToken cancellationToken)
    {
        // the filter is a case-insensitive partial match, the exact name and the length are checked here
        for (var page = 0;; page++)
        {
            var result = await resourcesClient.GetResourcesPageAsync(customerId, name, page, PageSize, cancellationToken);
            var match = result.Content.FirstOrDefault(r => r.Meta?.Name == name && r.Length == length);
            if (match is not null)
                return new MoreAppResource(match.Id, match.Meta!.Name, length, match.Meta.ContentType);
            if (result.Last != false || result.Content.Count == 0)
                return null;
        }
    }

    private static string ContentTypeFromExtension(string extension) => extension.ToLowerInvariant() switch
    {
        "png" => "image/png",
        "jpg" or "jpeg" => "image/jpeg",
        "gif" => "image/gif",
        "svg" => "image/svg+xml",
        "webp" => "image/webp",
        "pdf" => "application/pdf",
        _ => "application/octet-stream"
    };
}
