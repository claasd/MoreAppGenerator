namespace MoreAppBuilder.Implementation;

internal class PhotoElement : InputElement<IPhotoElement>, IPhotoElement
{
    public enum PhotoQuality {
        Best,
        High,
        Low
    }
    public PhotoElement(string id, string label, PhotoQuality quality = PhotoQuality.High, bool allowDeviceSelection = false) : base("com.moreapps:photo:1", id, label, false)
    {
        Field.Properties["data_name"] = id.Trim();
        Field.Properties["label_text"] = label.Trim();
        Field.Properties["required"] = false;
        Field.Properties["quality"] = "best";
        Field.Properties["allow_library"] = allowDeviceSelection;
        Field.Properties["full_size_preview"] = false;
        Field.Properties["save_to_gallery"] = false;
        Field.Properties["quality"] = quality.ToString().ToLower();
    }

    public IPhotoElement Id(string identifier)
    {
        Field.Properties["data_name"] = identifier.Trim();
        return this;
    }

    public IPhotoElement Label(string label)
    {
        Field.Properties["label_text"] = label.Trim();
        return this;
    }

    public IPhotoElement Required()
    {
        Field.Properties["required"] = true;
        return this;
    }

    public IPhotoElement BestQuality()
    {
        Field.Properties["quality"] = nameof(PhotoQuality.Best).ToLower();
        return this;
    }

    public IPhotoElement HighQuality()
    {
        Field.Properties["quality"] = nameof(PhotoQuality.High).ToLower();
        return this;
    }

    public IPhotoElement FastUploadQuality()
    {
        Field.Properties["quality"] = nameof(PhotoQuality.Low).ToLower();
        return this;
    }

    public IPhotoElement AllowDeviceSelection()
    {
        Field.Properties["allow_library"] = true;
        return this;
    }

    public IPhotoElement DisallowDeviceSelection()
    {
        Field.Properties["allow_library"] = false;
        return this;
    }

    public IPhotoElement SaveToGallery()
    {
        Field.Properties["save_to_gallery"] = true;
        return this;
    }

    public IPhotoElement Multiple(int minPhotos, int maxPhotos)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minPhotos);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxPhotos, Math.Max(1, minPhotos));
        Field.Properties["isMultiple"] = true;
        Field.Properties["min_photos"] = minPhotos;
        Field.Properties["max_photos"] = maxPhotos;
        return this;
    }

    internal bool IsMultiple => Field.Properties.TryGetValue("isMultiple", out var value) && value is true;
    internal int MinPhotos => Field.Properties.TryGetValue("min_photos", out var value) ? Convert.ToInt32(value) : 0;
}