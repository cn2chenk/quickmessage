using Microsoft.AspNetCore.Identity;

namespace QuickMessage.Modules.Identity.Models;

/// <summary>
/// 用户实体类，继承自IdentityUser以支持ASP.NET Core Identity功能
/// </summary>
public class User : IdentityUser<string>
{

}
