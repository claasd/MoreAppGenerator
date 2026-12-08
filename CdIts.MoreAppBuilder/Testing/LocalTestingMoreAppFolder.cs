using MoreAppBuilder.Implementation;

namespace MoreAppBuilder.Testing;

class MoreAppDevFolderBuilder(LocalTestingMoreAppFactory factory, string id, string name) : IFolderBuilder, IFolder, IFolderPhotoDefaults
{
    public string Id { get; } = id;
    public string Uid { get; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = name;
    public IFormBuilder Form(string id, string name) => Factory.Form(id, name, this);

    public IMultiLangFormBuilder MultiLangForm(MoreAppLanguageInstance data, string formId, string? languageId = null) => 
        Factory.MultiLangForm(data, formId, this, languageId);

    public LocalTestingMoreAppFactory Factory { get; set; } = factory;
    [Obsolete("Use Icon(MoreAppIcon)")]
    public IFolderBuilder Icon(string icon) => this;
    public IFolderBuilder Icon(MoreAppIcon icon) => this;
    public IFolderBuilder Description(string description) => this;
    public IFolderBuilder HideInApp() => this;
    public PhotoDefaults PhotoDefaults { get; private set; } = new();
    public IFolderBuilder DefaultPhotoQualityBest() => SetPhotoDefaults(PhotoDefaults with { Quality = PhotoElement.PhotoQuality.Best });
    public IFolderBuilder DefaultPhotoQualityHigh() => SetPhotoDefaults(PhotoDefaults with { Quality = PhotoElement.PhotoQuality.High });
    public IFolderBuilder DefaultPhotoQualityFast() => SetPhotoDefaults(PhotoDefaults with { Quality = PhotoElement.PhotoQuality.Low });
    public IFolderBuilder DefaultAllowPhotoDeviceSelection() => SetPhotoDefaults(PhotoDefaults with { AllowDeviceSelection = true });
    public IFolderBuilder DefaultDisallowPhotoDeviceSelection() => SetPhotoDefaults(PhotoDefaults with { AllowDeviceSelection = false });

    private IFolderBuilder SetPhotoDefaults(PhotoDefaults photoDefaults)
    {
        PhotoDefaults = photoDefaults;
        return this;
    }
    public Task<IFolder> BuildAsync() => Task.FromResult<IFolder>(this);
}