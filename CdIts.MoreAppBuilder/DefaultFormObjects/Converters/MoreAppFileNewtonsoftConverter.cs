namespace MoreAppBuilder.DefaultFormObjects.Converters;


public sealed class MoreAppFileNewtonsoftConverter : MoreAppReferenceNewtonsoftConverter<MoreAppFile>
{
    protected override MoreAppFile Create(IReadOnlyList<string> values) => new(values);
}