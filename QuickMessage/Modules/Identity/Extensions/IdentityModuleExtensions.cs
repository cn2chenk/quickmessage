using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuickMessage.Infrastructure.Database;
using QuickMessage.Modules.Identity.Configuration;
using QuickMessage.Modules.Identity.Data;
using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.Services;

namespace QuickMessage.Modules.Identity.Extensions;

/// <summary>
/// 身份认证模块服务注册扩展
/// 提供完整的身份认证、授权和权限管理功能
/// </summary>
public static class IdentityModuleExtensions
{
    /// <summary>
    /// 注册完整的身份认证模块（使用 ApplicationDbContext）
    /// 推荐使用此方法
    /// </summary>
    public static IServiceCollection AddIdentityModule<TContext>(
        this IServiceCollection services,
        IConfiguration configuration)
        where TContext : DbContext
    {
        // 1. 注册 Identity 模块配置器作为 IModuleDbContext
        services.AddSingleton<IModuleDbContext, IdentityModuleDbContext>();

        // 2. 配置 Identity 选项
        services.Configure<IdentitySettings>(configuration.GetSection("IdentitySettings"));

        // 3. 配置 ASP.NET Core Identity（使用主上下文）
        services.AddIdentity<User, Role>(options =>
        {
            // 密码配置
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
            options.Password.RequiredUniqueChars = 1;

            // 用户配置
            options.User.RequireUniqueEmail = true;

            // 锁定配置
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // 登录配置
            options.SignIn.RequireConfirmedEmail = false;
            options.SignIn.RequireConfirmedPhoneNumber = false;
        })
        .AddEntityFrameworkStores<TContext>()  // 使用主上下文
        .AddDefaultTokenProviders();

        // 4. 注册权限系统
        services.AddIdentityPermissions();

        // 5. 注册业务服务
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddSingleton<IPermissionManager, PermissionManager>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuditLogService, AuditLogService>();

        return services;
    }
}

/*
* 使用示例： 
* 
* 在 Program.cs 或 Startup.cs 中注册：
* 
* // 1. 定义数据库上下文
* public class ApplicationDbContext : IdentityDbContext<User, Role, string>
* {
*     public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
*         : base(options)
*     {
*     }
* 
*     protected override void OnModelCreating(ModelBuilder builder)
*     {
*         base.OnModelCreating(builder);
*         
*         // 自定义表名（可选）
*         builder.Entity<User>().ToTable("Users");
*         builder.Entity<Role>().ToTable("Roles");
*         builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
*         builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
*         builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
*         builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");
*         builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
*     }
* }
* 
* // 2. 在 Program.cs 中注册服务
* var builder = WebApplication.CreateBuilder(args);
* 
* // 注册数据库上下文
* builder.Services.AddDbContext<ApplicationDbContext>(options =>
*     options.UseSqlServer(
*         builder.Configuration.GetConnectionString("DefaultConnection")));
* 
* // 注册身份认证模块（指定数据库上下文类型）
* builder.Services.AddIdentityModule<ApplicationDbContext>(builder.Configuration);
* 
* // 或者使用模块化数据库上下文
* builder.Services.AddIdentityModule(builder.Configuration.GetConnectionString("DefaultConnection"), builder.Configuration);
* 
* // 其他模块注册自己的权限提供者
* builder.Services.AddPermissionProvider<MessagePermissionProvider>();
* builder.Services.AddPermissionProvider<FilePermissionProvider>();
* 
* // 注册认证
* builder.Services.AddAuthentication()
*     .AddJwtBearer(options =>
*     {
*         // JWT配置
*     });
* 
* var app = builder.Build();
* 
* // 使用认证和授权
* app.UseAuthentication();
* app.UseAuthorization();
* 
* app.Run();
*/