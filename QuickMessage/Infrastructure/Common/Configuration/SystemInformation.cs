namespace QuickMessage.Infrastructure.Common.Configuration;

/// <summary>
/// 提供对系统相关信息和实用工具的访问。
/// </summary>
public class SystemInformation
{
    /// <summary>
    /// 应用程序名称。
    /// </summary>
    public static string ApplicationName { get; set; } = "QuickMessage";

    /// <summary>
    /// 版本号
    /// </summary>
    public string Version { get; set; } = "0.00.000";

    /// <summary>
    /// 版权所有
    /// </summary>
    public string Copyright { get; set; } = string.Empty;

    /// <summary>
    /// 开发者
    /// </summary>
    public string Author { get; set; } = "27s.top";
}
