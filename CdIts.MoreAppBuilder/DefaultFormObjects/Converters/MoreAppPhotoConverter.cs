namespace MoreAppBuilder.DefaultFormObjects.Converters;

public sealed class MoreAppPhotoConverter : MoreAppReferenceConverter<MoreAppPhoto>
{
    protected override MoreAppPhoto Create(IReadOnlyList<string> values) => new(values);
}
