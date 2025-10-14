namespace QuickMessage.Modules.Identity.Data;

/// <summary>
/// 身份认证模块ID生成器
/// </summary>
public static class IdGenerator
{
    /// <summary>
    /// userId 前缀
    /// </summary>
    /// <returns></returns>
    public static string UserId() => $"usr_{Infrastructure.Common.Utils.IdGenerator.GenerateId()}";

    /// <summary>
    /// roleId 前缀
    /// </summary>
    /// <returns></returns>
    public static string RoleId() => $"role_{Infrastructure.Common.Utils.IdGenerator.GenerateId()}";

    /// <summary>
    /// alogId 前缀
    /// </summary>
    /// <returns></returns>
    public static string AuditLogId() => $"alog_{Infrastructure.Common.Utils.IdGenerator.GenerateId()}";
}
