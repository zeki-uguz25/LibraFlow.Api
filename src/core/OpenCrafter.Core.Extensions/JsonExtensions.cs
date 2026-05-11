using Newtonsoft.Json;

namespace OpenCrafter.Core.Extensions;

public static class JsonExtensions
{
    public static string ToJson(this object obj, bool indented = false)
    {
        return JsonConvert.SerializeObject(obj, indented ? Formatting.Indented : Formatting.None);
    }

    public static T? Deserialize<T>(this string json)
    {
        return JsonConvert.DeserializeObject<T>(json);
    }
}
