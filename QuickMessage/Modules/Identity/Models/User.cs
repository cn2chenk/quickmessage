using Microsoft.AspNetCore.Identity;

namespace QuickMessage.Modules.Identity.Models;

/// <summary>
/// 用户实体类，继承自IdentityUser以支持ASP.NET Core Identity功能
/// </summary>
public class User : IdentityUser<string>
{
    /// <summary>
    /// 构造函数，初始化用户ID
    /// </summary>
    public User()
    {
        Id = Guid.NewGuid().ToString();
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 真实姓名
    /// </summary>
    public string RealName { get; set; } = string.Empty;

    /// <summary>
    /// 头像URL
    /// </summary>
    public string Avatar { get; set; } = string.Empty;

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
    /// 最后登录时间
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// 用户备注
    /// </summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>
    /// 用户额外的直接权限（除角色权限外）
    /// 存储格式：权限名称的JSON数组
    /// </summary>
    public string ExtraPermissions { get; set; } = "[]";

    /// <summary>
    /// 导航属性：用户角色关联
    /// </summary>
    public virtual ICollection<IdentityUserRole<string>> UserRoles { get; set; } = new List<IdentityUserRole<string>>();
}