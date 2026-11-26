using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace SoundWave.Shared.Extensions;

public static class EnumExtensions
{
    public static string GetDisplayName(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        return field?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
    }
}
