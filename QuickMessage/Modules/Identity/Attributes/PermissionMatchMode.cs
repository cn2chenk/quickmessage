namespace QuickMessage.Modules.Identity.Attributes;

/// <summary>
/// 权限匹配模式
/// </summary>
public enum PermissionMatchMode
{
    /// <summary>
    /// 需要拥有所有指定权限
    /// </summary>
    All,

    /// <summary>
    /// 需要拥有任一指定权限
    /// </summary>
    Any
}
