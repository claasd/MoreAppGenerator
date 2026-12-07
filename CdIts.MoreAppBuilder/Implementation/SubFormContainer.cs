using MoreAppBuilder.Implementation.Model.Forms;
using Newtonsoft.Json;

namespace MoreAppBuilder.Implementation;

internal class SubFormContainer<T> : FormContainer<T>, ISubformContainer<T> where T : class
{
    public SubFormContainer(string id, string label, PhotoElement.PhotoQuality defaultPhotoQuality,
        bool defaultAllowDeviceSelection) : base(defaultPhotoQuality, defaultAllowDeviceSelection)
    {
        Field.Properties["data_name"] = id.Trim();
        Field.Properties["label_text"] = label.Trim();
        Field.Properties["add_button_text"] = "Add";
        Field.Properties["itemHtml"] = "Item";
    }

    public T Minimum(int i)
    {
        Field.Properties["min_items"] = i;
        return this as T;
    }

    public T Maximum(int i)
    {
        Field.Properties["max_items"] = i;
        return this as T;
    }

    public T ItemDescription(string desc)
    {
        Field.Properties["itemHtml"] = desc;
        return this as T;
    }

    public T AddButtonText(string label)
    {
        Field.Properties["add_button_text"] = label;
        return this as T;
    }

    public T Id(string identifier)
    {
        Field.Properties["data_name"] = identifier.Trim();
        return this as T;
    }

    public T Label(string label)
    {
        Field.Properties["label_text"] = label.Trim();
        return this as T;
    }

    internal override void Consolidate()
    {
        Elements.ForEach(e => e.Consolidate());
        Field.Properties["form"] = new SubForm
        {
            Uid = Guid.NewGuid().ToString("N")[..24],
            Fields = Elements.Select(e => e.Field).ToList(),
            Rules = Elements.SelectMany(e => e.Rules.Select(rule => (rule, e.Field.Uid)))
                .Select((item, index) => item.rule.ToRule(item.Uid, $"#{index}")).ToList(),
            Settings = new Settings
            {
                Interaction = Settings.InteractionValue.MANUAL_UPLOAD,
                SaveMode = Settings.SaveModeValue.SAVE_AND_CLOSE_ONLY,
                SearchSettings = new SearchSettings()
            }
        };
    }

    internal override string HashValue()
    {
        var props = new Dictionary<string, object>(Field.Properties);
        props.Remove("form");
        string? ruleHash = null;
        // make distinction to keep legacy hashes for fields with only one rule
        if (Rules?.Count == 1)
            ruleHash = Rules[0].HashValue();
        else if (Rules?.Count > 1)
            ruleHash = Hash(Rules.Select(r => r.HashValue()).ToArray());
        return Hash(Field.Widget, JsonConvert.SerializeObject(props), ruleHash,
            Hash(Elements.Select(e => e.HashValue()).ToArray()));
    }
}