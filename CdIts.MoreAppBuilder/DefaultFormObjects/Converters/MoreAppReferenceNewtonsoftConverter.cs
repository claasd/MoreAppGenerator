using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MoreAppBuilder.DefaultFormObjects.Converters;

/// <summary>
/// Newtonsoft (Json.NET) converter: reads a reference either from a string or from an array of strings.
/// Writes a single reference as string and multiple references as array.
/// </summary>
public abstract class MoreAppReferenceNewtonsoftConverter<T> : JsonConverter<T?> where T : MoreAppFile
{
    protected abstract T Create(IReadOnlyList<string> values);

    public override void WriteJson(JsonWriter writer, T? value, JsonSerializer serializer)
    {
        if (value is null)
        {
            writer.WriteNull();
            return;
        }

        if (value.Values.Count == 1)
        {
            writer.WriteValue(value.Value);
            return;
        }

        writer.WriteStartArray();
        foreach (var reference in value.Values)
        {
            writer.WriteValue(reference);
        }
        writer.WriteEndArray();
    }

    public override T? ReadJson(JsonReader reader, Type objectType, T? existingValue, bool hasExistingValue,
        JsonSerializer serializer)
    {
        var token = JToken.Load(reader);
        var values = token.Type switch
        {
            JTokenType.Null or JTokenType.Undefined => [],
            JTokenType.Array => token.Children().Select(t => t.Type == JTokenType.Null ? null : t.ToString()).ToList(),
            _ => new List<string?> { token.ToString() }
        };

        var references = values
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v!)
            .ToList();
        return references.Count == 0 ? null : Create(references);
    }
}
