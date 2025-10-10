using QuickMessage.Modules.Identity.Models;

namespace QuickMessage.Modules.Identity.Permissions;

/// <summary>
/// 权限提供者接口，各模块实现此接口以提供自身权限定义
/// 通过依赖注入注册到系统，实现权限的统一管理和授权
/// </summary>
public interface IPermissionProvider
{
    /// <summary>
    /// 获取模块的所有权限字符串列表
    /// </summary>
    /// <returns>权限字符串集合</returns>
    IEnumerable<string> GetPermissions();

    /// <summary>
    /// 权限分组标识（通常为模块名称）
    /// 用于在权限管理界面中对权限进行分类显示
    /// </summary>
    string Group { get; }

    /// <summary>
    /// 分组显示名称（中文名称）
    /// </summary>
    string GroupDisplayName { get; }

    /// <summary>
    /// 获取权限详细描述信息列表
    /// 包含权限名称、描述、是否可分配等元数据
    /// </summary>
    /// <returns>权限描述信息集合</returns>
    IEnumerable<PermissionDescriptor> GetPermissionDescriptors();

    /// <summary>
    /// 权限提供者优先级，数值越小优先级越高
    /// 用于控制权限加载顺序
    /// </summary>
    int Priority => 100;
}