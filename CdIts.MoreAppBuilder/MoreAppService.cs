using Caffoa;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MoreAppBuilder.Implementation;

namespace MoreAppBuilder;

public class MoreAppService(int customerId, string secret, IMoreAppCaching? caching = null) : IMoreAppFileService
{
    public static ILogger Logger { get; set; } = NullLogger.Instance;
    private readonly RestClient _client = new(customerId, secret);
    private readonly IMoreAppCaching _caching = caching ?? new DummyCaching();
    public IMoreAppBuilder Builder() => new Implementation.MoreAppBuilder(_client, _caching);
    public async Task<IFormInfo?> ExistingFormById(string id) => await FormBuilder.ExistingFormById(_client, id);
    public async Task<IFormInfo?> ExistingFormByName(string name) => await FormBuilder.ExistingFormByName(_client, name);
    public async Task<Stream> DownloadSubmissionFile(string fileId, CancellationToken cancellationToken = default)
    {
        var result = await DownloadSubmissionFileWithHeaders(fileId, cancellationToken);
        return result.Stream;
    }

    public async Task<CaffoaStreamResult> DownloadSubmissionFileWithHeaders(string fileId,
        CancellationToken cancellationToken = default) =>
        await Submissions.DownloadSubmissionFile(_client, fileId, cancellationToken);
    public async Task<MoreAppReadInfo> ReverseAsync(string id, string versionId, bool useLangFile, string lang = "en") => await FormBuilder.ReadAsync(_client, id, versionId, useLangFile, lang);

    public Task<IDataSource> ExistingDataSource(string name, bool allowUseCache = true) => DataSource.LoadAsync(_client, name, _caching, allowUseCache);
    public Task<List<IActiveDataSource>> ExistingDataSources() => ActiveDataSource.LoadAllAsync(_client);
    public Task DeleteDataSource(string dataSourceId) => ActiveDataSource.DeleteAsync(_client, dataSourceId);
    public Task DeleteDataSource(IDataSource dataSource) => ActiveDataSource.DeleteAsync(_client, dataSource.Id);
    public Task<IGroup> ExistingGroup(string name, bool allowUseCache = true) => GroupBuilder.LoadAsync(_client, name, _caching, allowUseCache);
    public Task<IGroup> ExistingGroupById(string id, bool allowUseCache = true) => GroupBuilder.LoadByIdAsync(_client, id, _caching, allowUseCache);
    public IMoreAppTaskService TaskService(IFormInfo form) => new MoreAppTaskService(_client, form);

    /// <summary>
    /// Returns the resource with the name of the file (without extension) and the same length.
    /// If no such resource exists, the file is uploaded and the new resource is returned.
    /// With <paramref name="allowUseCache"/> the cache is checked first, the result is always stored in the cache.
    /// </summary>
    public Task<IResource> EnsureResourceAsync(string fileName, byte[] content, bool shared = false,
        bool allowUseCache = true, CancellationToken cancellationToken = default) =>
        Resources.EnsureResourceAsync(_client, _caching, fileName, content, shared, allowUseCache, cancellationToken);

    /// <summary>
    /// Returns the resource with the given id or null if it does not exist.
    /// With <paramref name="allowUseCache"/> the cache is checked first, a found resource is always stored in the cache.
    /// </summary>
    public Task<IResource?> GetResourceAsync(string id, bool allowUseCache = true,
        CancellationToken cancellationToken = default) =>
        Resources.GetResourceAsync(_client, _caching, id, allowUseCache, cancellationToken);

    /// <summary>
    /// Returns resources whose name contains <paramref name="search"/>.
    /// Returns at most 50 entries, there is no pagination. If more resources match, the remaining ones are not returned.
    /// </summary>
    /// <param name="search">Text that must be contained in the resource name.</param>
    /// <param name="comparison">
    /// How the name is compared. Default is <see cref="StringComparison.Ordinal"/> (case-sensitive),
    /// use <see cref="StringComparison.OrdinalIgnoreCase"/> to ignore case.
    /// With a case-sensitive comparison the 50 entries are filtered afterwards, so fewer entries may be returned
    /// even though more matching resources exist.
    /// </param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public Task<IReadOnlyList<IResource>> FindResourcesAsync(string search,
        StringComparison comparison = StringComparison.Ordinal, CancellationToken cancellationToken = default) =>
        Resources.FindResourcesAsync(_client, search, comparison, cancellationToken);

    /// <summary>
    /// Downloads the content of the resource.
    /// </summary>
    public Task<byte[]> DownloadResourceAsync(IResource resource, CancellationToken cancellationToken = default) =>
        Resources.DownloadResourceAsync(_client, resource, cancellationToken);
}