namespace MoreAppBuilder;

public interface IFolderBuilder
{
    [Obsolete("Use Icon(MoreAppIcon)")]
    IFolderBuilder Icon(string icon);
    IFolderBuilder Icon(MoreAppIcon icon);
    IFolderBuilder Description(string description);
    IFolderBuilder HideInApp();
    /// <summary>
    /// Default photo quality for forms created in this folder. Forms can override it.
    /// </summary>
    IFolderBuilder DefaultPhotoQualityBest();
    /// <inheritdoc cref="DefaultPhotoQualityBest"/>
    IFolderBuilder DefaultPhotoQualityHigh();
    /// <inheritdoc cref="DefaultPhotoQualityBest"/>
    IFolderBuilder DefaultPhotoQualityFast();
    /// <summary>
    /// Photos of forms created in this folder allow selecting images from the device by default. Forms can override it.
    /// </summary>
    IFolderBuilder DefaultAllowPhotoDeviceSelection();
    /// <summary>
    /// Photos of forms created in this folder do not allow selecting images from the device by default (default).
    /// Forms can override it.
    /// </summary>
    IFolderBuilder DefaultDisallowPhotoDeviceSelection();
    Task<IFolder> BuildAsync();
    public string Name { get; set; }
}

public interface IMultiLangFolderBuilder : IFolderBuilder
{
    [Obsolete("Use Icon(MoreAppIcon)")]
    new IMultiLangFolderBuilder Icon(string icon);
    new IMultiLangFolderBuilder Icon(MoreAppIcon icon);
    new IMultiLangFolderBuilder HideInApp();
    new IMultiLangFolderBuilder Description(string description);
    new IMultiLangFolderBuilder DefaultPhotoQualityBest();
    new IMultiLangFolderBuilder DefaultPhotoQualityHigh();
    new IMultiLangFolderBuilder DefaultPhotoQualityFast();
    new IMultiLangFolderBuilder DefaultAllowPhotoDeviceSelection();
    new IMultiLangFolderBuilder DefaultDisallowPhotoDeviceSelection();
    new Task<IMultiLangFolder> BuildAsync();
}

public interface IFolder
{
    string Id { get; }
    string Uid { get; }
    string Name { get; }
    IFormBuilder Form(string id, string name);
    IMultiLangFormBuilder MultiLangForm(MoreAppLanguageInstance data, string formId, string? languageId = null);
}

public interface IMultiLangFolder : IFolder
{
    IMultiLangFormBuilder MultiLangForm(string formId, string? languageId = null);
    public string Language { get; }
}
