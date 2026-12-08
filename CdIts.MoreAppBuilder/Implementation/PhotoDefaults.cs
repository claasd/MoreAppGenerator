namespace MoreAppBuilder.Implementation;

/// <summary>
/// Default settings for photo elements, set on folders and forms and passed on to their photo elements.
/// </summary>
internal sealed record PhotoDefaults(
    PhotoElement.PhotoQuality Quality = PhotoElement.PhotoQuality.High,
    bool AllowDeviceSelection = false)
{
    /// <summary>
    /// The photo defaults of the folder, or the global defaults if the folder has none.
    /// </summary>
    public static PhotoDefaults Of(IFolder? folder) =>
        (folder as IFolderPhotoDefaults)?.PhotoDefaults ?? new PhotoDefaults();
}

/// <summary>
/// Implemented by folders that pass photo defaults on to their forms.
/// </summary>
internal interface IFolderPhotoDefaults
{
    PhotoDefaults PhotoDefaults { get; }
}
