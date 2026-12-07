using MoreAppBuilder.DefaultFormObjects;
using MoreAppBuilder.Implementation;
using MoreAppBuilder.Implementation.Model.Forms;
using Newtonsoft.Json.Linq;

namespace MoreAppBuilder.Testing;

internal class LocalTestingFormBuilder(string id, string label, IFolder? folder) :  FormContainer<IFormBuilder>(PhotoElement.PhotoQuality.High, false), IFormBuilder, IFormInfo
{
    public string Id { get; } = Guid.NewGuid().ToString("N");
    string IFormInfo.Name => id;
    public string Label { get; private set; } = label;
    public IReadOnlyCollection<string> Tags { get; } = [];
    public IFormBuilder Tag(string tag) => this;
    [Obsolete("Use Icon(MoreAppIcon)")]
    public IFormBuilder Icon(string icon) => this;
    public IFormBuilder Icon(MoreAppIcon icon) => this;

    public IFormBuilder InAppDescription(string inAppDesc) => this;
    public IFormBuilder Name(string label)
    {
        Label = label;
        return this;
    }

    public async Task<IFormInfo> BuildAsync(bool removeDrafts = true)
    {
        await Task.Yield(); 
        return this;
    }

    public string GetHash()
    {
        throw new NotImplementedException();
    }

    public string CreateOpenApiSpec()
    {
        throw new NotImplementedException();
    }

    public IFormBuilder Description(string desc) => this;
    public IFormBuilder AddToGroup(params IGroup[] group) => this;
    public IFormBuilder FolderPosition(int position) => this;
    public IFormBuilder RemoveGrantsNotIncluded() => this;
    public IFormBuilder ClearGroups() => this;

    public static MoreAppLocation TestLocation { get; set; } = new MoreAppLocation
    {
        Location = new MoreAppLocationInfo
        {
            Road = "Test Road",
            HouseNumber = "123",
            City = "Berlin",
            PostalCode = "10115",
            Country = "Germany"
        },
        Coordinates = new MoreAppCoordinates
        {
            Latitude = 52.5200,
            Longitude = 13.4050
        },
        FormattedValue = "Test Road 123, 10115 Berlin, Germany"
    };
    public static JObject Json(IEnumerable<Element> elements, JObject? testData = null)
    {
        var data = testData ?? new JObject();
        foreach (var element in elements)
        {
            if(!element.Field.Properties.ContainsKey("data_name"))
                continue;
            if(element is ReadOnlyTextElement)
                continue; // Skip read-only text elements
            element.Consolidate();
            var name = element.Field.Properties["data_name"].ToString()!;
            if(data.ContainsKey(name))
                continue; // Skip if already exists in data
            if (element is MultiLangSubFormElement sub1)
                data[name] = new JArray() { Json(sub1.Elements) };
            else if (element is SubFormElement sub2)
                data[name] = new JArray() { Json(sub2.Elements) };
            else if (element is SearchElement { DataSource: LocalTestingDataSource devDataSource })
                data[name] = JObject.FromObject(devDataSource.Data);
            else if (element is PhotoElement { IsMultiple: true } multiPhoto)
                data[name] = new JArray(Enumerable.Range(0, Math.Max(1, multiPhoto.MinPhotos))
                    .Select(_ => $"gridfs://registrationFiles/{Guid.NewGuid()}"));
            else if (element is PhotoElement or DrawingElement or SignatureElement)
                data[name] = $"gridfs://registrationFiles/{Guid.NewGuid()}";
            else if (element is CheckboxItem)
                data[name] = true;
            else if (element is LocationElement)
                data[name] = JObject.FromObject(TestLocation);
            else if (element.Field.Properties.TryGetValue("default_value", out var defaultValue) && !string.IsNullOrWhiteSpace(defaultValue?.ToString()))
                data[name] = defaultValue.ToString();
            else if (element is NumberElement)
                data[name] = 10;
            else if (element.Field.Properties.TryGetValue("radio_options", out var radioOptions) && radioOptions is ICollection<string> radioOptionList && radioOptionList.Any())
                data[name] = radioOptionList.FirstOrDefault();
            else if (element.Field.Properties.TryGetValue("radio_options", out var radioOptions2) && radioOptions2 is ICollection<LookupOption> radioOptionList2 && radioOptionList2.Any())
                data[name] = radioOptionList2.FirstOrDefault()?.Id;
            else if (element.Field.Properties.TryGetValue("options", out var options) && options is ICollection<string> optionList && optionList.Any())
                data[name] = optionList.FirstOrDefault();
            else if (element.Field.Properties.TryGetValue("options", out var options2) && options2 is ICollection<LookupOption> optionList2 && optionList2.Any())
                data[name] = optionList2.FirstOrDefault()?.Id;
            else
                data[name] = element.Field.Properties["label_text"].ToString();
        }

        return data;
    }
    public string Json() => Json(Elements).ToString();
}