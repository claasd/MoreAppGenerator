using CdIts.CosmosExtensions;
using Microsoft.Azure.Cosmos;
using MoreAppBuilder.Cache.Model;
using MoreAppBuilder.Implementation;

namespace MoreAppBuilder.Cache;

public class MoreAppCosmosCache(Container container, bool cacheLatestOnly = false, bool returnCacheOnMismatch = false) : IMoreAppCaching
{
    public bool ReturnCacheOnMismatch { get; set; } = returnCacheOnMismatch;
    public bool CacheLatestOnly { get; set; } = cacheLatestOnly;
    public TimeSpan? CacheDuration { get; set; } = TimeSpan.FromDays(14);
    public List<string> IgnoreFormPrefixes { get; } = [];

    public List<CosmosFormCache.CacheType> DisabledCaches { get; set; } = [];
    public void DisableAllCaches()
    {
        DisabledCaches = Enum.GetValues<CosmosFormCache.CacheType>().ToList();
    }
    
    public async ValueTask<string?> FindElementIdAsync(int customerId, string name, CosmosFormCache.CacheType type,
        string hash)
    {
        if(IgnoreFormPrefixes.Any(prefix => name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
            return null;
        if (DisabledCaches.Contains(type))
            return null;
        var query = container.GetItemLinqQueryable<CosmosFormCache>().Where(c =>
            c.CustomerId == customerId && c.FormName == name && c.Type == type);
        if(!ReturnCacheOnMismatch)
            query = query.Where(c=>c.Hash == hash);
        if (CacheLatestOnly)
            query = query.Where(c => c.IsLatest);
        return await query.OrderByDescending(c=>c.Timestamp).Select(c => c.ElementId).FirstOrDefaultItemAsync();
    }

    public ValueTask<string?> FindFormIdByHashAsync(int customerId, string name, string hash)
        => FindElementIdAsync(customerId, name, CosmosFormCache.CacheType.Form, hash);

    public ValueTask<string?> FindFolderIdByHashAsync(int customerId, string name, string hash) 
        => FindElementIdAsync(customerId, name, CosmosFormCache.CacheType.Folder, hash);

    public ValueTask<IDataSource?> FindDataSourceByHashAsync(int customerId, string name, string hash)
        => FindDataSourceIntAsync(customerId, name, hash);

    public async ValueTask<IDataSource?> FindDataSourceIntAsync(int customerId, string name, string? hash = null)
    {
        if(IgnoreFormPrefixes.Any(prefix => name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
            return null;
        if (DisabledCaches.Contains(CosmosFormCache.CacheType.DataSource))
            return null;
        var query = container.GetItemLinqQueryable<CosmosFormCache>().Where(c =>
            c.CustomerId == customerId && c.FormName == name && c.Type == CosmosFormCache.CacheType.DataSource);
        if (hash != null && !ReturnCacheOnMismatch)
            query = query.Where(c => c.Hash == hash);
        if (CacheLatestOnly)
            query = query.Where(c => c.IsLatest);
        var result = await query.OrderByDescending(c => c.Timestamp).Select(c => new
            {
                Id = c.ElementId,
                Columns = c.Columns,
            })
            .FirstOrDefaultItemAsync();
        return result == null ? null : new DataSource(result.Id, name, result.Columns);
    }

    public ValueTask<IDataSource?> FindLatestDataSourceAsync(int customerId, string name)
        => FindDataSourceIntAsync(customerId, name);

    private async ValueTask StoreAsync(int customerId, string name, string hash, string id,
        CosmosFormCache.CacheType type, IReadOnlyList<string>? columns = null) =>
        await container.UpsertItemAsync(new CosmosFormCache
        {
            Id = CacheLatestOnly ? $"{customerId}-{type}-{name}" : Guid.NewGuid().ToString(),
            CustomerId = customerId,
            FormName = name,
            Hash = hash,
            ElementId = id,
            Type = type,
            Columns = columns?.ToList() ?? [],
            IsLatest = CacheLatestOnly,
            TimeToLive = (int) (CacheDuration?.TotalSeconds ?? -1),
            Timestamp = DateTimeOffset.UtcNow
        });

    public  ValueTask StoreFormIdAsync(int customerId, string name, string hash, string id) =>
        StoreAsync(customerId, name, hash, id, CosmosFormCache.CacheType.Form);


    public ValueTask StoreFolderIdAsync(int customerId, string name, string hash, string id) =>
        StoreAsync(customerId, name, hash, id, CosmosFormCache.CacheType.Folder);
        

    public ValueTask StoreDataSourceAsync(int customerId, string hash, IDataSource dataSource) =>
        StoreAsync(customerId, dataSource.Name, hash, dataSource.Id, CosmosFormCache.CacheType.DataSource, dataSource.Columns);

    public async ValueTask<string?> FindGroupIdAsync(int customerId, string name) =>
        await container.GetItemLinqQueryable<CosmosFormCache>().Where(c =>
                c.CustomerId == customerId && c.FormName == name)
            .Where(c => c.Type == CosmosFormCache.CacheType.Group)
            .Select(c => c.ElementId)
            .FirstOrDefaultItemAsync();

    public async Task<string?> FindGroupNameAsync(int customerId, string groupId) =>
        await container.GetItemLinqQueryable<CosmosFormCache>().Where(c =>
                c.CustomerId == customerId && c.ElementId == groupId)
            .Where(c => c.Type == CosmosFormCache.CacheType.Group)
            .Select(c => c.FormName)
            .FirstOrDefaultItemAsync();

    public ValueTask StoreGroupIdAsync(int customerId, string name, string id)
     => StoreAsync(customerId, name, id, id, CosmosFormCache.CacheType.Group);

    public ValueTask<IResource?> FindResourceAsync(int customerId, string name, long length) =>
        FindResourceIntAsync(c => c.CustomerId == customerId && c.Type == CosmosFormCache.CacheType.Resource
                                  && c.FormName == name && c.Length == length);

    public ValueTask<IResource?> FindResourceByIdAsync(int customerId, string id) =>
        FindResourceIntAsync(c => c.CustomerId == customerId && c.Type == CosmosFormCache.CacheType.Resource
                                  && c.ElementId == id);

    private async ValueTask<IResource?> FindResourceIntAsync(
        System.Linq.Expressions.Expression<Func<CosmosFormCache, bool>> filter)
    {
        if (DisabledCaches.Contains(CosmosFormCache.CacheType.Resource))
            return null;
        var result = await container.GetItemLinqQueryable<CosmosFormCache>().Where(filter)
            .OrderByDescending(c => c.Timestamp)
            .Select(c => new { c.ElementId, c.FormName, c.Length, c.ContentType })
            .FirstOrDefaultItemAsync();
        return result == null
            ? null
            : new MoreAppResource(result.ElementId, result.FormName, result.Length ?? 0, result.ContentType ?? "");
    }

    // one entry per resource id, a resource never changes its content
    public async ValueTask StoreResourceAsync(int customerId, IResource resource) =>
        await container.UpsertItemAsync(new CosmosFormCache
        {
            Id = $"{customerId}-{CosmosFormCache.CacheType.Resource}-{resource.Id}",
            CustomerId = customerId,
            FormName = resource.Name,
            Hash = resource.Length.ToString(),
            ElementId = resource.Id,
            Type = CosmosFormCache.CacheType.Resource,
            Length = resource.Length,
            ContentType = resource.ContentType,
            IsLatest = true,
            TimeToLive = (int) (CacheDuration?.TotalSeconds ?? -1),
            Timestamp = DateTimeOffset.UtcNow
        });
    
}