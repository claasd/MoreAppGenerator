using MoreAppBuilder.DefaultFormObjects.Converters;
using System.Text.Json.Serialization;

namespace MoreAppBuilder.DefaultFormObjects;

/// <summary>
/// Reference to one or more registration files. In json, a single reference is a string,
/// multiple references are an array of strings.
/// </summary>
[JsonConverter(typeof(MoreAppFileConverter))]
[Newtonsoft.Json.JsonConverter(typeof(MoreAppFileNewtonsoftConverter))]
public class MoreAppFile
{
    private static string EmptyMessage => "File must not be empty.";

    private static string InvalidPrefixMessage => "Not a registration files reference (photo, document, ...)";

    private static string RequiredPrefix => "gridfs://registrationFiles/";

    public MoreAppFile(string reference, string? emptyMessage = null)
        : this([reference], emptyMessage)
    {
    }

    public MoreAppFile(IEnumerable<string> references, string? emptyMessage = null)
    {
        var values = references.ToList();
        if (values.Count == 0)
        {
            throw new ArgumentException(emptyMessage ?? EmptyMessage, nameof(references));
        }

        foreach (var reference in values)
        {
            if (string.IsNullOrWhiteSpace(reference))
            {
                throw new ArgumentException(emptyMessage ?? EmptyMessage, nameof(references));
            }

            if (!reference.StartsWith(RequiredPrefix, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(InvalidPrefixMessage, nameof(references));
            }
        }

        Values = values;
    }

    /// <summary>
    /// all references
    /// </summary>
    public IReadOnlyList<string> Values { get; }

    /// <summary>
    /// the first reference
    /// </summary>
    public string Value => Values[0];

    /// <summary>
    /// the id of the first reference
    /// </summary>
    public string Id => GetId(Value);

    /// <summary>
    /// the ids of all references
    /// </summary>
    public IReadOnlyList<string> Ids => Values.Select(GetId).ToList();

    public MoreAppFile ToFileType() => new(Values);

    private static string GetId(string reference) => reference.Split('/')[^1];
}
