using MoreAppBuilder.DefaultFormObjects.Converters;
using System.Text.Json.Serialization;

namespace MoreAppBuilder.DefaultFormObjects;

[JsonConverter(typeof(MoreAppPhotoConverter))]
[Newtonsoft.Json.JsonConverter(typeof(MoreAppPhotoNewtonsoftConverter))]
public class MoreAppPhoto : MoreAppFile
{
    private static string EmptyMessage => "Photo must not be empty.";

    public MoreAppPhoto(string reference) : base(reference, EmptyMessage)
    {
    }

    public MoreAppPhoto(IEnumerable<string> references) : base(references, EmptyMessage)
    {
    }
}
