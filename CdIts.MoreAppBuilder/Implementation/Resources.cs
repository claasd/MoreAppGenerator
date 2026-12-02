using System.Net.Http.Headers;
using MoreAppBuilder.Implementation.Client;

namespace MoreAppBuilder.Implementation;

internal record MoreAppResource(string Id, string Name, long Length, string ContentType) : IResource;

internal static class Resources
{
    private const int PageSize = 50;

    internal static async Task<IResource> EnsureResourceAsync(RestClient client, string fileName, byte[] content,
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
        payload.Add(new StringContent(extension.ToUpperInvariant()), "importFormat");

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
