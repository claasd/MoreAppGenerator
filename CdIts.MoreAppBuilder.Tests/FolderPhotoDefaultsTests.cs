using MoreAppBuilder;

namespace CdIts.MoreAppBuilder.Tests;

/// <summary>
/// Photo defaults set on a folder are passed on to the forms of the folder.
/// The folder is resolved from the cache, so no HTTP call is made. The resulting photo settings are compared
/// via the form hash, which contains all element properties. The reference form lies in a folder without
/// defaults, because the folder is part of the form hash.
/// </summary>
public class FolderPhotoDefaultsTests
{
    private sealed class CachedFolderCaching : IMoreAppCaching
    {
        public ValueTask<string?> FindFormIdByHashAsync(int customerId, string name, string hash) => new((string?)null);
        public ValueTask<string?> FindFolderIdByHashAsync(int customerId, string name, string hash) => new("folderUid");
        public ValueTask<IDataSource?> FindDataSourceByHashAsync(int customerId, string name, string hash) => new((IDataSource?)null);
        public ValueTask<IDataSource?> FindLatestDataSourceAsync(int customerId, string name) => new((IDataSource?)null);
        public ValueTask StoreFormIdAsync(int customerId, string name, string hash, string id) => ValueTask.CompletedTask;
        public ValueTask StoreFolderIdAsync(int customerId, string name, string hash, string id) => ValueTask.CompletedTask;
        public ValueTask StoreDataSourceAsync(int customerId, string hash, IDataSource dataSource) => ValueTask.CompletedTask;
        public ValueTask<string?> FindGroupIdAsync(int customerId, string name) => new((string?)null);
        public Task<string?> FindGroupNameAsync(int customerId, string groupId) => Task.FromResult<string?>(null);
        public ValueTask StoreGroupIdAsync(int customerId, string name, string id) => ValueTask.CompletedTask;
        public ValueTask<IResource?> FindResourceAsync(int customerId, string name, long length) => new((IResource?)null);
        public ValueTask<IResource?> FindResourceByIdAsync(int customerId, string id) => new((IResource?)null);
        public ValueTask StoreResourceAsync(int customerId, IResource resource) => ValueTask.CompletedTask;
    }

    private static readonly MoreAppService Service = new(1, "secret", new CachedFolderCaching());

    private static async Task<IFolder> Folder(Func<IFolderBuilder, IFolderBuilder> configure) =>
        await configure(Service.Builder().Folder("folder", "Folder")).BuildAsync();

    private static async Task<IFormBuilder> ReferenceForm() => (await Folder(f => f)).Form("form", "Form");

    private static string HashWithPhotoAndSubForm(IFormBuilder form)
    {
        form.AddPhoto("photo", "Photo");
        form.AddSubForm("sub", "Sub").AddPhoto("subPhoto", "Sub photo");
        return form.GetHash();
    }

    [Fact]
    public async Task FormInFolder_InheritsFolderDefaults()
    {
        var folder = await Folder(f => f.DefaultPhotoQualityBest().DefaultAllowPhotoDeviceSelection());

        var expected = HashWithPhotoAndSubForm((await ReferenceForm())
            .DefaultPhotoQualityBest()
            .DefaultAllowPhotoDeviceSelection());
        Assert.Equal(expected, HashWithPhotoAndSubForm(folder.Form("form", "Form")));
        Assert.NotEqual(HashWithPhotoAndSubForm(await ReferenceForm()), expected);
    }

    [Fact]
    public async Task FormDefaults_OverrideFolderDefaults()
    {
        var folder = await Folder(f => f.DefaultPhotoQualityBest().DefaultAllowPhotoDeviceSelection());

        var form = folder.Form("form", "Form")
            .DefaultPhotoQualityHigh()
            .DefaultDisallowPhotoDeviceSelection();

        Assert.Equal(HashWithPhotoAndSubForm(await ReferenceForm()), HashWithPhotoAndSubForm(form));
    }

    [Fact]
    public async Task FolderDisallow_ResetsAllow()
    {
        var folder = await Folder(f => f.DefaultAllowPhotoDeviceSelection().DefaultDisallowPhotoDeviceSelection());

        Assert.Equal(HashWithPhotoAndSubForm(await ReferenceForm()),
            HashWithPhotoAndSubForm(folder.Form("form", "Form")));
    }

    [Fact]
    public async Task FolderDefaults_DoNotChangeFolderHash()
    {
        string? plainHash = null;
        string? withDefaultsHash = null;
        var caching = new HashRecordingCaching(hash => plainHash ??= hash, hash => withDefaultsHash = hash);
        var service = new MoreAppService(1, "secret", caching);

        await service.Builder().Folder("folder", "Folder").BuildAsync();
        caching.RecordSecond = true;
        await service.Builder().Folder("folder", "Folder")
            .DefaultPhotoQualityBest()
            .DefaultAllowPhotoDeviceSelection()
            .BuildAsync();

        Assert.NotNull(plainHash);
        Assert.Equal(plainHash, withDefaultsHash);
    }

    private sealed class HashRecordingCaching(Action<string> first, Action<string> second) : IMoreAppCaching
    {
        private readonly CachedFolderCaching _inner = new();
        public bool RecordSecond { get; set; }

        public ValueTask<string?> FindFolderIdByHashAsync(int customerId, string name, string hash)
        {
            if (RecordSecond) second(hash);
            else first(hash);
            return new("folderUid");
        }

        public ValueTask<string?> FindFormIdByHashAsync(int customerId, string name, string hash) => _inner.FindFormIdByHashAsync(customerId, name, hash);
        public ValueTask<IDataSource?> FindDataSourceByHashAsync(int customerId, string name, string hash) => _inner.FindDataSourceByHashAsync(customerId, name, hash);
        public ValueTask<IDataSource?> FindLatestDataSourceAsync(int customerId, string name) => _inner.FindLatestDataSourceAsync(customerId, name);
        public ValueTask StoreFormIdAsync(int customerId, string name, string hash, string id) => ValueTask.CompletedTask;
        public ValueTask StoreFolderIdAsync(int customerId, string name, string hash, string id) => ValueTask.CompletedTask;
        public ValueTask StoreDataSourceAsync(int customerId, string hash, IDataSource dataSource) => ValueTask.CompletedTask;
        public ValueTask<string?> FindGroupIdAsync(int customerId, string name) => _inner.FindGroupIdAsync(customerId, name);
        public Task<string?> FindGroupNameAsync(int customerId, string groupId) => _inner.FindGroupNameAsync(customerId, groupId);
        public ValueTask StoreGroupIdAsync(int customerId, string name, string id) => ValueTask.CompletedTask;
        public ValueTask<IResource?> FindResourceAsync(int customerId, string name, long length) => _inner.FindResourceAsync(customerId, name, length);
        public ValueTask<IResource?> FindResourceByIdAsync(int customerId, string id) => _inner.FindResourceByIdAsync(customerId, id);
        public ValueTask StoreResourceAsync(int customerId, IResource resource) => ValueTask.CompletedTask;
    }
}
