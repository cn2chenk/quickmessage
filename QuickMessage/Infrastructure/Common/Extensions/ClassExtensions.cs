using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace QuickMessage.Infrastructure.Common.Extensions;

/// <summary>
/// Provides extension methods for working with class metadata, such as retrieving display names from attributes.
/// </summary>
public static class ClassExtensions
{
    /// <summary>
    /// 获取类的显示名称（从 DisplayAttribute 中获取）
    /// </summary>
    /// <param name="type">类型</param>
    /// <returns>显示名称，如果未找到则返回类型的名称</returns>
    public static string GetDisplayName(this Type type)
    {
        var attribute = type.GetCustomAttribute<DisplayAttribute>();
        return attribute?.Name ?? type.Name;
    }
}