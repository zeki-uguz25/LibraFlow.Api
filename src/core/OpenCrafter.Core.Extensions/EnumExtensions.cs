using System.ComponentModel;
using System.Reflection;

namespace OpenCrafter.Core.Extensions;

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        FieldInfo? field = value.GetType().GetField(value.ToString());
        if (field is null) return value.ToString();
        var attribute = field.GetCustomAttribute<DescriptionAttribute>();
        return attribute?.Description ?? value.ToString();
    }

    public static T? ToEnum<T>(this string value) where T : struct, Enum
    {
        return Enum.TryParse<T>(value, true, out var result) ? result : null;
    }
}
