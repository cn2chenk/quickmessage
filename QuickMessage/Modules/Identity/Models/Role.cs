using Microsoft.AspNetCore.Identity;

namespace QuickMessage.Modules.Identity.Models;

/// <summary>
/// 角色实体类，继承自IdentityRole以支持ASP.NET Core Identity功能
/// </summary>
public class Role : IdentityRole<string>
{

}
