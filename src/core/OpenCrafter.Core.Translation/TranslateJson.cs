using Newtonsoft.Json;

namespace OpenCrafter.Core.Translation;

public class TranslateJson
{
    [JsonProperty("en")]
    public string En { get; set; } = string.Empty;

    [JsonProperty("tr")]
    public string? Tr { get; set; }

    [JsonProperty("de")]
    public string? De { get; set; }

    [JsonProperty("fr")]
    public string? Fr { get; set; }

    public TranslateJson() { }

    public TranslateJson(string en, string? tr = null, string? de = null, string? fr = null)
    {
        En = en;
        Tr = tr;
        De = de;
        Fr = fr;
    }

    public string Resolve(string language)
    {
        return language.ToLowerInvariant() switch
        {
            "tr" => Tr ?? En,
            "de" => De ?? En,
            "fr" => Fr ?? En,
            _ => En
        };
    }

    public static TranslateJson FromJson(string json)
    {
        return JsonConvert.DeserializeObject<TranslateJson>(json) ?? new TranslateJson();
    }

    public string ToJson()
    {
        return JsonConvert.SerializeObject(this);
    }

    public override string ToString() => En;
}
