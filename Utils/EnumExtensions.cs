using System.ComponentModel;

namespace RealTimeCollaborativeApp.Utils;

public static class EnumExtensions
{
    // Get the Description attribute value if exists, else enum name
    public static string GetDescription(this Enum enumValue)
    {
        var field = enumValue.GetType().GetField(enumValue.ToString());
        var attribute = field.GetCustomAttributes(typeof(DescriptionAttribute), false)
                             .Cast<DescriptionAttribute>()
                             .FirstOrDefault();
        return attribute != null ? attribute.Description : enumValue.ToString();
    }

    // Parse enum from string, case insensitive, returns default(T) if parsing fails
    public static T ParseEnum<T>(this string value, T defaultValue) where T : struct, Enum
    {
        if (Enum.TryParse(value, true, out T result))
            return result;
        return defaultValue;
    }
}


// Example usage:
//string statusStr = "inactive";
//UserStatus status = statusStr.ParseEnum(UserStatus.Active); // Will parse to Inactive, default Active if fail

