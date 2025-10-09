using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace QuickMessage.Infrastructure.Common.Extensions;

/// <summary>
/// 枚举扩展方法
/// </summary>
public static class EnumExtensions
{
    /// <summary>
    /// 获取枚举的显示名称（从 DisplayAttribute 中获取）
    /// </summary>
    /// <param name="value">枚举值</param>
    /// <returns>显示名称，如果未找到则返回枚举值的字符串形式</returns>
    public static string GetDisplayName(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        if (field == null) return value.ToString();

        var attribute = field.GetCustomAttribute<DisplayAttribute>();
        return attribute?.Name ?? value.ToString();
    }
}
