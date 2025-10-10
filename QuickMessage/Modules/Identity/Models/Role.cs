using Microsoft.AspNetCore.Identity;

namespace QuickMessage.Modules.Identity.Models;

/// <summary>
/// 角色实体类，继承自IdentityRole以支持ASP.NET Core Identity功能
/// </summary>
public class Role : IdentityRole<string>
{
    /// <summary>
    /// 构造函数，初始化角色ID
    /// </summary>
    public Role()
    {
        Id = Guid.NewGuid().ToString();
        CreatedAt = DateTime.UtcNow;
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
    /// 是否为系统内置角色（内置角色不可删除）
    /// </summary>
    public bool IsBuiltIn { get; set; } = false;

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 角色拥有的权限列表
    /// 存储格式：权限名称的JSON数组，如：["identity.users.view", "identity.users.create"]
    /// </summary>
    public string Permissions { get; set; } = "[]";

    /// <summary>
    /// 导航属性：角色用户关联
    /// </summary>
    public virtual ICollection<IdentityUserRole<string>> UserRoles { get; set; } = new List<IdentityUserRole<string>>();
}