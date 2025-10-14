using Microsoft.AspNetCore.Identity;
using QuickMessage.Infrastructure.Common.Utils;
using QuickMessage.Infrastructure.Database;
using QuickMessage.Modules.Identity.Data;

namespace QuickMessage.Modules.Identity.Models;

/// <summary>
/// 用户实体类，继承自IdentityUser以支持ASP.NET Core Identity功能
/// </summary>
public class User : IdentityUser<string>, IAuditableEntity
{
    /// <summary>
    /// 构造函数，初始化用户ID
    /// </summary>
    public User()
    {
        Id = Data.IdGenerator.UserId();
        CreatedAt = DateTimeUtils.Now;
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
    /// 手机号码
    /// </summary>
    public new string? PhoneNumber { get; set; }

    /// <summary>
    /// 性别：0-未知，1-男，2-女
    /// </summary>
    public int? Gender { get; set; } = 0;

    /// <summary>
    /// 生日
    /// </summary>
    public DateTime? Birthday { get; set; }

    /// <summary>
    /// 所在部门
    /// </summary>
    public string? Department { get; set; }

    /// <summary>
    /// 职位
    /// </summary>
    public string? Position { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// 是否已验证邮箱
    /// </summary>
    public bool IsEmailVerified { get; set; } = false;

    /// <summary>
    /// 是否已验证手机
    /// </summary>
    public bool IsPhoneVerified { get; set; } = false;

    /// <summary>
    /// 登录失败次数
    /// </summary>
    public int LoginFailedCount { get; set; } = 0;

    /// <summary>
    /// 账户锁定时间
    /// </summary>
    public new DateTime? LockoutEnd { get; set; }

    /// <summary>
    /// 密码最后修改时间
    /// </summary>
    public DateTime? PasswordChangedAt { get; set; }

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
    /// 最后登录IP
    /// </summary>
    public string? LastLoginIp { get; set; }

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
    /// 用户偏好设置（JSON格式）
    /// </summary>
    public string? Preferences { get; set; }

    /// <summary>
    /// 导航属性：用户角色关联
    /// </summary>
    public virtual ICollection<IdentityUserRole<string>> UserRoles { get; set; } = new List<IdentityUserRole<string>>();

    /// <summary>
    /// 导航属性：用户声明
    /// </summary>
    public virtual ICollection<IdentityUserClaim<string>> Claims { get; set; } = new List<IdentityUserClaim<string>>();

    /// <summary>
    /// 导航属性：用户登录记录
    /// </summary>
    public virtual ICollection<IdentityUserLogin<string>> Logins { get; set; } = new List<IdentityUserLogin<string>>();

    /// <summary>
    /// 导航属性：用户令牌
    /// </summary>
    public virtual ICollection<IdentityUserToken<string>> Tokens { get; set; } = new List<IdentityUserToken<string>>();
}