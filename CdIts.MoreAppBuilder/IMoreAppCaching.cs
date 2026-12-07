using MoreAppBuilder.Implementation;

namespace MoreAppBuilder;

public interface IMoreAppCaching
{
    ValueTask<string?> FindFormIdByHashAsync(int customerId, string name, string hash);
    ValueTask<string?> FindFolderIdByHashAsync(int customerId, string name, string hash);
    ValueTask<IDataSource?> FindDataSourceByHashAsync(int customerId, string name, string hash);
    ValueTask<IDataSource?> FindLatestDataSourceAsync(int customerId, string name);
    ValueTask StoreFormIdAsync(int customerId, string name, string hash, string id);
    ValueTask StoreFolderIdAsync(int customerId, string name, string hash, string id);
    ValueTask StoreDataSourceAsync(int customerId, string hash, IDataSource dataSource);
    ValueTask<string?> FindGroupIdAsync(int customerId, string name);
    Task<string?> FindGroupNameAsync(int customerId, string groupId);
    ValueTask StoreGroupIdAsync(int customerId, string name, string id);
    ValueTask<IResource?> FindResourceAsync(int customerId, string name, long length);
    ValueTask<IResource?> FindResourceByIdAsync(int customerId, string id);
    ValueTask StoreResourceAsync(int customerId, IResource resource);
}