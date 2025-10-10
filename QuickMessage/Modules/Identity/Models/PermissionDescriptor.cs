namespace QuickMessage.Modules.Identity.Models;

/// <summary>
/// 权限描述信息，定义单个权限的详细元数据
/// </summary>
public class PermissionDescriptor
{
    /// <summary>
    /// 权限唯一标识符（如：system.user.management）
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 权限显示名称（中文）
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// 权限详细描述
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// 是否可分配给角色或用户
    /// false 表示系统内部权限，不对外开放
    /// </summary>
    public bool IsAssignable { get; set; } = true;

    /// <summary>
    /// 是否为内置权限
    /// 内置权限不可删除或修改
    /// </summary>
    public bool IsBuiltIn { get; set; } = true;

    /// <summary>
    /// 父权限名称
    /// 用于构建权限树形结构
    /// </summary>
    public string ParentName { get; set; } = string.Empty;

    /// <summary>
    /// 权限分组
    /// </summary>
    public string Group { get; set; } = string.Empty;

    /// <summary>
    /// 权限排序顺序
    /// </summary>
    public int Order { get; set; }
}
