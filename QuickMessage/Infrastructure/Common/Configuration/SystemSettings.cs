namespace QuickMessage.Infrastructure.Common.Configuration;

/// <summary>
/// 表示系统的配置设置集合。
/// </summary>
public class SystemSettings
{
    /// <summary>
    /// 数据库连接字符串。
    /// </summary>
    public static string DatabaseConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// 是否启用日志记录。
    /// </summary>
    public static bool EnableLogging { get; set; }

    /// <summary>
    /// 最大重试次数。
    /// </summary>
    public static int MaxRetryAttempts { get; set; }
}
