using System.ComponentModel;
using System.Reflection;

namespace IP.BL.Domain.Extensions;

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        if (member == null) return value.ToString();

        var attr = member.GetCustomAttribute<DescriptionAttribute>();
        return attr?.Description ?? value.ToString();

    }
}