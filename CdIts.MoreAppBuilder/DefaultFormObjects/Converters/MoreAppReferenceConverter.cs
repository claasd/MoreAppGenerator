using System.Text.Json;
using System.Text.Json.Serialization;

namespace MoreAppBuilder.DefaultFormObjects.Converters;

/// <summary>
/// Reads a reference either from a string or from an array of strings.
/// Writes a single reference as string and multiple references as array.
/// </summary>
public abstract class MoreAppReferenceConverter<T> : JsonConverter<T?> where T : MoreAppFile
{
    protected abstract T Create(IReadOnlyList<string> values);

    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var references = new List<string>();
        switch (reader.TokenType)
        {
            case JsonTokenType.Null:
                return null;
            case JsonTokenType.String:
                AddIfNotEmpty(references, reader.GetString());
                break;
            case JsonTokenType.StartArray:
                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.String:
                            AddIfNotEmpty(references, reader.GetString());
                            break;
                        case JsonTokenType.Null:
                            break;
                        default:
                            throw new JsonException(
                                $"Unexpected token {reader.TokenType} in reference array of {typeof(T).Name}.");
                    }
                }
                break;
            default:
                throw new JsonException($"Unexpected token {reader.TokenType} for {typeof(T).Name}.");
        }

        return references.Count == 0 ? null : Create(references);
    }

    public override void Write(Utf8JsonWriter writer, T? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        if (value.Values.Count == 1)
        {
            writer.WriteStringValue(value.Value);
            return;
        }

        writer.WriteStartArray();
        foreach (var reference in value.Values)
        {
            writer.WriteStringValue(reference);
        }
        writer.WriteEndArray();
    }

    private static void AddIfNotEmpty(List<string> references, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            references.Add(value);
    }
}
