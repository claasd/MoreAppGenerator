using MoreAppBuilder.DefaultFormObjects;
using System.Text.Json;
using System.Text.Json.Serialization;
using NewtonsoftConvert = Newtonsoft.Json.JsonConvert;
using NewtonsoftProperty = Newtonsoft.Json.JsonPropertyAttribute;

namespace CdIts.MoreAppBuilder.Tests.DefaultFormObjects;

public class MoreAppPhotoConverterTests
{
    private const string Prefix = "gridfs://registrationFiles/";

    public enum Serializer
    {
        SystemTextJson,
        Newtonsoft
    }

    public static TheoryData<Serializer> Serializers => new() { Serializer.SystemTextJson, Serializer.Newtonsoft };

    private class Submission
    {
        [JsonPropertyName("photo")]
        [NewtonsoftProperty("photo")]
        public MoreAppPhoto? Photo { get; set; }
    }

    private static Submission Deserialize(Serializer serializer, string json) => serializer switch
    {
        Serializer.SystemTextJson => JsonSerializer.Deserialize<Submission>(json)!,
        Serializer.Newtonsoft => NewtonsoftConvert.DeserializeObject<Submission>(json)!,
        _ => throw new ArgumentOutOfRangeException(nameof(serializer))
    };

    [Theory]
    [MemberData(nameof(Serializers))]
    public void Deserialize_ElementMissing_ReturnsNull(Serializer serializer)
    {
        const string json = """{}""";

        var result = Deserialize(serializer, json);

        Assert.Null(result.Photo);
    }

    [Theory]
    [MemberData(nameof(Serializers))]
    public void Deserialize_ElementNull_ReturnsNull(Serializer serializer)
    {
        const string json = """{"photo": null}""";

        var result = Deserialize(serializer, json);

        Assert.Null(result.Photo);
    }

    [Theory]
    [MemberData(nameof(Serializers))]
    public void Deserialize_EmptyList_ReturnsNull(Serializer serializer)
    {
        const string json = """{"photo": []}""";

        var result = Deserialize(serializer, json);

        Assert.Null(result.Photo);
    }

    [Theory]
    [MemberData(nameof(Serializers))]
    public void Deserialize_SingleElement_ReturnsPhotoWithOneReference(Serializer serializer)
    {
        const string json = $$"""{"photo": "{{Prefix}}id1"}""";

        var result = Deserialize(serializer, json);

        Assert.NotNull(result.Photo);
        Assert.IsType<MoreAppPhoto>(result.Photo);
        Assert.Equal([$"{Prefix}id1"], result.Photo.Values);
        Assert.Equal($"{Prefix}id1", result.Photo.Value);
        Assert.Equal("id1", result.Photo.Id);
        Assert.Equal(["id1"], result.Photo.Ids);
    }

    [Theory]
    [MemberData(nameof(Serializers))]
    public void Deserialize_ThreeElements_ReturnsPhotoWithAllReferences(Serializer serializer)
    {
        const string json = $$"""{"photo": ["{{Prefix}}id1", "{{Prefix}}id2", "{{Prefix}}id3"]}""";

        var result = Deserialize(serializer, json);

        Assert.NotNull(result.Photo);
        Assert.IsType<MoreAppPhoto>(result.Photo);
        Assert.Equal([$"{Prefix}id1", $"{Prefix}id2", $"{Prefix}id3"], result.Photo.Values);
        Assert.Equal($"{Prefix}id1", result.Photo.Value);
        Assert.Equal("id1", result.Photo.Id);
        Assert.Equal(["id1", "id2", "id3"], result.Photo.Ids);
    }
}
