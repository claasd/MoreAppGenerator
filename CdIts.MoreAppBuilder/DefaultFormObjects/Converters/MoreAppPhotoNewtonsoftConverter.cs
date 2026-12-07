namespace MoreAppBuilder.DefaultFormObjects.Converters;

public sealed class MoreAppPhotoNewtonsoftConverter : MoreAppReferenceNewtonsoftConverter<MoreAppPhoto>
{
    protected override MoreAppPhoto Create(IReadOnlyList<string> values) => new(values);
}
