namespace MoreAppBuilder.Testing;

internal class LocalTestingMoreAppMultiLangFolderBuilder(LocalTestingMoreAppFactory factory, MoreAppLanguageInstance languageData, string id, string langSectionId)
    : MoreAppDevFolderBuilder(factory, id, languageData.FolderName(langSectionId)), IMultiLangFolderBuilder, IMultiLangFolder
{
    [Obsolete("Use Icon(MoreAppIcon)")]
    public new IMultiLangFolderBuilder Icon(string icon) => this;
    public new IMultiLangFolderBuilder Icon(MoreAppIcon icon) => this;

    public new IMultiLangFolderBuilder Description(string description) => this;

    public new async Task<IMultiLangFolder> BuildAsync()
    {
        await Task.Yield();
        return this;
    }

    public new IMultiLangFolderBuilder HideInApp() => this;

    public new IMultiLangFolderBuilder DefaultPhotoQualityBest()
    {
        base.DefaultPhotoQualityBest();
        return this;
    }

    public new IMultiLangFolderBuilder DefaultPhotoQualityHigh()
    {
        base.DefaultPhotoQualityHigh();
        return this;
    }

    public new IMultiLangFolderBuilder DefaultPhotoQualityFast()
    {
        base.DefaultPhotoQualityFast();
        return this;
    }

    public new IMultiLangFolderBuilder DefaultAllowPhotoDeviceSelection()
    {
        base.DefaultAllowPhotoDeviceSelection();
        return this;
    }

    public new IMultiLangFolderBuilder DefaultDisallowPhotoDeviceSelection()
    {
        base.DefaultDisallowPhotoDeviceSelection();
        return this;
    }
    public IMultiLangFormBuilder MultiLangForm(string formId, string? languageId = null) => Factory.MultiLangForm(languageData, formId, this, langSectionId);

    public string Language => languageData.Language;
}