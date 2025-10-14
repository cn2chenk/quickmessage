using Microsoft.AspNetCore.Identity;
using QuickMessage.Infrastructure.Common.Utils;
using QuickMessage.Infrastructure.Database;

namespace QuickMessage.Modules.Identity.Models;

/// <summary>
/// 角色实体类，继承自IdentityRole以支持ASP.NET Core Identity功能
/// </summary>
public class Role : IdentityRole<string>, IAuditableEntity
{
    /// <summary>
    /// 构造函数，初始化角色ID
    /// </summary>
    public Role()
    {
        Id = Data.IdGenerator.RoleId();
        CreatedAt = DateTimeUtils.Now;
    }

    /// <summary>
    /// 构造函数，指定角色名称
    /// </summary>
    /// <param name="roleName">角色名称</param>
    public Role(string roleName) : this()
    {
        Name = roleName;
        NormalizedName = roleName.ToUpper();
    }

    /// <summary>
    /// 角色显示名称（中文名称）
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// 角色描述
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// 角色类型：0-普通角色，1-管理角色，2-系统角色
    /// </summary>
    public int? RoleType { get; set; } = 0;

    /// <summary>
    /// 角色级别（数值越大级别越高）
    /// </summary>
    public int? Level { get; set; } = 0;

    /// <summary>
    /// 角色排序
    /// </summary>
    public int? Sort { get; set; } = 0;

    /// <summary>
    /// 角色图标
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// 角色颜色
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// 是否为系统内置角色（内置角色不可删除）
    /// </summary>
    public bool IsBuiltIn { get; set; } = false;

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 是否为默认角色（新用户注册时自动分配）
    /// </summary>
    public bool IsDefault { get; set; } = false;

    /// <summary>
    /// 最大用户数量（0表示无限制）
    /// </summary>
    public int? MaxUserCount { get; set; } = 0;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 创建者ID
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// 最后更新者ID
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 角色拥有的权限列表
    /// 存储格式：权限名称的JSON数组，如：["identity.users.view", "identity.users.create"]
    /// </summary>
    public string Permissions { get; set; } = "[]";

    /// <summary>
    /// 角色扩展属性（JSON格式）
    /// </summary>
    public string? ExtendedProperties { get; set; }

    /// <summary>
    /// 导航属性：角色用户关联
    /// </summary>
    public virtual ICollection<IdentityUserRole<string>> UserRoles { get; set; } = new List<IdentityUserRole<string>>();

    /// <summary>
    /// 导航属性：角色声明
    /// </summary>
    public virtual ICollection<IdentityRoleClaim<string>> RoleClaims { get; set; } = new List<IdentityRoleClaim<string>>();
}