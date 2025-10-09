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

    /// <summary>
    /// 数据中心 ID（用于分布式 ID 生成，0-31）。
    /// </summary>
    public static int DataCenterId { get; set; } = 0;

    /// <summary>
    /// 机器 ID（用于分布式 ID 生成，0-31）。
    /// </summary>
    public static int MachineId { get; set; } = 0;

    /// <summary>
    /// 系统加密密钥（AES Key），建议16/24/32字节，生产环境请安全管理。
    /// </summary>
    public static string CryptoKey { get; set; } = "QmSysKey2025@AES!";

    /// <summary>
    /// 系统加密IV（AES IV），建议16字节，生产环境请安全管理。
    /// </summary>
    public static string CryptoIV { get; set; } = "QmSysIV2025@AES!";
}
