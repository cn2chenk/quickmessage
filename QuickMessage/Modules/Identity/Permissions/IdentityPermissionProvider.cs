using QuickMessage.Modules.Identity.Models;

namespace QuickMessage.Modules.Identity.Permissions;

/// <summary>
/// 身份认证模块权限提供者
/// 定义身份认证和授权相关的所有权限
/// </summary>
public class IdentityPermissionProvider : IPermissionProvider
{
    /// <summary>
    /// 权限分组标识
    /// </summary>
    public string Group => "Identity";

    /// <summary>
    /// 分组显示名称
    /// </summary>
    public string GroupDisplayName => "身份认证";

    /// <summary>
    /// 优先级（身份认证模块优先级较高）
    /// </summary>
    public int Priority => 10;

    /// <summary>
    /// 获取所有权限字符串
    /// </summary>
    public IEnumerable<string> GetPermissions()
    {
        return GetPermissionDescriptors().Select(p => p.Name);
    }

    /// <summary>
    /// 获取权限详细描述信息
    /// </summary>
    public IEnumerable<PermissionDescriptor> GetPermissionDescriptors()
    {
        return new List<PermissionDescriptor>
        {
            // 用户管理权限
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Users.View,
                DisplayName = "查看用户",
                Description = "查看用户列表和用户详细信息",
                Group = Group,
                Order = 1
            },
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Users.Create,
                DisplayName = "创建用户",
                Description = "创建新用户账号",
                Group = Group,
                Order = 2
            },
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Users.Edit,
                DisplayName = "编辑用户",
                Description = "修改用户信息",
                Group = Group,
                Order = 3
            },
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Users.Delete,
                DisplayName = "删除用户",
                Description = "删除用户账号",
                Group = Group,
                Order = 4
            },
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Users.ResetPassword,
                DisplayName = "重置密码",
                Description = "重置用户密码",
                Group = Group,
                Order = 5
            },
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Users.Disable,
                DisplayName = "禁用/启用用户",
                Description = "禁用或启用用户账号",
                Group = Group,
                Order = 6
            },

            // 角色管理权限
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Roles.View,
                DisplayName = "查看角色",
                Description = "查看角色列表和角色详细信息",
                Group = Group,
                Order = 10
            },
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Roles.Create,
                DisplayName = "创建角色",
                Description = "创建新角色",
                Group = Group,
                Order = 11
            },
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Roles.Edit,
                DisplayName = "编辑角色",
                Description = "修改角色信息和权限配置",
                Group = Group,
                Order = 12
            },
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Roles.Delete,
                DisplayName = "删除角色",
                Description = "删除角色",
                Group = Group,
                Order = 13
            },
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Roles.AssignPermissions,
                DisplayName = "分配权限",
                Description = "为角色分配或移除权限",
                Group = Group,
                Order = 14
            },

            // 权限管理权限
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Permissions.View,
                DisplayName = "查看权限",
                Description = "查看系统所有权限定义",
                Group = Group,
                Order = 20
            },
            new PermissionDescriptor
            {
                Name = IdentityPermissions.Permissions.Assign,
                DisplayName = "分配权限",
                Description = "为用户或角色分配权限",
                Group = Group,
                Order = 21
            },

            // 系统管理员权限
            new PermissionDescriptor
            {
                Name = IdentityPermissions.System.Admin,
                DisplayName = "系统管理员",
                Description = "拥有所有系统权限的超级管理员",
                Group = Group,
                IsAssignable = false, // 超级权限不可通过界面分配
                Order = 30
            },

            // 审计日志权限
            new PermissionDescriptor
            {
                Name = IdentityPermissions.AuditLogs.View,
                DisplayName = "查看审计日志",
                Description = "查看用户操作审计日志",
                Group = Group,
                Order = 40
            },
            new PermissionDescriptor
            {
                Name = IdentityPermissions.AuditLogs.Export,
                DisplayName = "导出审计日志",
                Description = "导出审计日志数据",
                Group = Group,
                Order = 41
            }
        };
    }
}