namespace QuickMessage.Infrastructure.Common.Utils;

/// <summary>
/// 日期时间工具类
/// </summary>
public class DateTimeUtils
{
    /// <summary>
    /// 获取当前时间（系统默认时区）
    /// </summary>
    public static DateTime Time => DateTime.UtcNow.AddHours(8);

    /// <summary>
    /// 获取当前时间（系统默认时区）
    /// </summary>
    public static DateTime Now => DateTime.UtcNow.AddHours(8);
}