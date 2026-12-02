namespace MoreAppBuilder;

public interface IResource
{
    string Id { get; }
    string Name { get; }
    long Length { get; }
    string ContentType { get; }
}
