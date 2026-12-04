using PharmacyMS.Domain.Common.Attributes;
using System.ComponentModel;
using System.Reflection;

namespace PharmacyMS.Domain.Common.Extensions
{
    public static class EnumExtensions
    {
        public static TAttribute? GetAttribute<TAttribute>(this Enum value) where TAttribute : Attribute
        {
            var field = value.GetType().GetField(value.ToString());
            return field?.GetCustomAttribute<TAttribute>();
        }

        public static string GetEnumDescription(this Enum value)
            => value.GetAttribute<DescriptionAttribute>()?.Description ?? value.ToString();

        public static int GetErrorCode(this Enum value)
            => value.GetAttribute<ErrorCodeAttribute>()?.Code ?? 0;
    }
}