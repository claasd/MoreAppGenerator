namespace MoreAppBuilder.DefaultFormObjects.Converters;

public sealed class MoreAppFileConverter : MoreAppReferenceConverter<MoreAppFile>
{
    protected override MoreAppFile Create(IReadOnlyList<string> values) => new(values);
}
