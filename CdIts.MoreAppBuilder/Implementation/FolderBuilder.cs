using Caffoa;
using Microsoft.Extensions.Logging;
using MoreAppBuilder.Implementation.Client;
using MoreAppBuilder.Implementation.Model.Forms;
using Newtonsoft.Json;

namespace MoreAppBuilder.Implementation;

internal class FolderBuilder : IFolderBuilder
{
    protected readonly RestClient Client;
    protected readonly IMoreAppCaching Caching;
    protected readonly IMoreAppBuilder Builder;
    private readonly FolderMetadataDto _metadata;
    private FolderDto.StatusValue _status = FolderDto.StatusValue.ACTIVE;
    private readonly string _id;
    protected PhotoDefaults PhotoDefaults { get; private set; } = new();

    public string Name
    {
        get => _metadata.Name;
        set => _metadata.Name = value;
    }

    internal FolderBuilder(RestClient client, IMoreAppCaching caching, IMoreAppBuilder builder, string id, string name)
    {
        _id = id;
        Client = client;
        Caching = caching;
        Builder = builder;
        _metadata = new FolderMetadataDto()
        {
            Description = GeneratorId,
            Name = name,
            Icon = MoreAppIcon.Folder.ToMoreAppValue()
        };
    }

    [Obsolete("Use Icon(MoreAppIcon)")]
    public IFolderBuilder Icon(string icon)
    {
        _metadata.Icon = icon;
        return this;
    }

    public IFolderBuilder Icon(MoreAppIcon icon)
    {
        _metadata.Icon = icon.ToMoreAppValue();
        return this;
    }

    public IFolderBuilder Description(string description)
    {
        _metadata.Description = $"{description}\n - {GeneratorId}";
        return this;
    }

    protected string GeneratorId => $"generatorId:{_id}";

    public IFolderBuilder HideInApp()
    {
        _status = FolderDto.StatusValue.HIDDEN;
        return this;
    }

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

    public async Task<IFolder> BuildAsync()
    {
        var logger = MoreAppService.Logger;
        logger.LogInformation("Building folder {Id} with name {Name}", _id, _metadata.Name);
        var hash = GetHash();
        var cached = await Caching.FindFolderIdByHashAsync(Client.CustomerId, _id, hash);
        if (cached != null)
        {
            logger.LogInformation("Found cached folder {Id} with name {Name}", _id, _metadata.Name);
            return new Folder(Builder, _id, cached, _metadata.Name, PhotoDefaults);
        }
        var folderClient = new MoreAppFoldersClient(Client.HttpClient);
        var folders = await folderClient.GetFoldersByCustomerIdAsync(Client.CustomerId);
        var folder =
            folders.FirstOrDefault(f => f.Meta?.Description != null && f.Meta.Description.Contains(GeneratorId));
        if (folder is null)
        {
            logger.LogInformation("Creating new folder {Id} with name {Name}", _id, _metadata.Name);
            folder = await folderClient.CreateFolderAsync(Client.CustomerId, new FolderDto()
            {
                Meta = _metadata,
                Status = _status
            });
        }
        else if (!folder.Meta.Equals(_metadata) || _status != folder.Status)
        {
            logger.LogInformation("Updating existing folder {Id} with name {Name}", _id, _metadata.Name);
            var patch = new JsonPatch();
            patch.AddReplace("/meta/name", _metadata.Name);
            patch.AddReplace("/meta/description", _metadata.Description);
            if (_metadata.Icon != null)
                patch.AddReplace("/meta/icon", _metadata.Icon);
            patch.AddReplace("/status", _status.Value());
            var data = JsonConvert.SerializeObject(patch);
            folder = await folderClient.UpdateFolderAsync(Client.CustomerId, folder.Id, patch);
        }
        else
        {
            logger.LogInformation("Using existing folder {Id} with name {Name}", _id, _metadata.Name);
        }

        await Caching.StoreFolderIdAsync(Client.CustomerId, _id, hash, folder.Id);
        return new Folder(Builder, _id, folder.Id, folder.Meta.Name, PhotoDefaults);
    }

    private string GetHash()
    {
        var data = JsonConvert.SerializeObject(_metadata);
        return Element.Hash(data, _status.Value());
    }
}

internal class MultiLangFolderBuilder : FolderBuilder, IMultiLangFolderBuilder
{
    private readonly MoreAppLanguageInstance _languageData;

    internal MultiLangFolderBuilder(RestClient client, IMoreAppCaching caching, IMoreAppBuilder builder, MoreAppLanguageInstance languageData,
        string id, string langFileSectionId)
        : base(client, caching, builder, id, languageData.FolderName(langFileSectionId))
    {
        _languageData = languageData;
        try
        {
            Description(languageData.FolderDesc(langFileSectionId));
        }
        catch (KeyNotFoundException)
        {
            /* okay */
        }
    }

    [Obsolete("Use Icon(MoreAppIcon)")]
    public new IMultiLangFolderBuilder Icon(string icon)
    {
        base.Icon(icon);
        return this;
    }

    public new IMultiLangFolderBuilder Icon(MoreAppIcon icon)
    {
        base.Icon(icon);
        return this;
    }

    public new IMultiLangFolderBuilder Description(string description)
    {
        base.Description(description);
        return this;
    }

    public new IMultiLangFolderBuilder HideInApp()
    {
        base.HideInApp();
        return this;
    }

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

    public new async Task<IMultiLangFolder> BuildAsync()
    {
        var folder = await base.BuildAsync();
        return new MultiLangFolder(Builder, _languageData, folder.Id, folder.Uid, folder.Name, PhotoDefaults);
    }
}