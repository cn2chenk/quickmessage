using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuickMessage.Infrastructure.Database;
using QuickMessage.Modules.Identity.Configuration;
using QuickMessage.Modules.Identity.Data;
using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.Services;

namespace QuickMessage.Modules.Identity.Extensions
{
    /// <summary>
    /// 身份认证模块服务注册扩展
    /// 提供完整的身份认证、授权和权限管理功能
    /// </summary>
    public static class IdentityModuleExtensions
    {
        /// <summary>
        /// 注册完整的身份认证模块（使用模块化数据库上下文）
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <param name="connectionString">数据库连接字符串</param>
        /// <param name="configuration">配置对象</param>
        /// <returns>服务集合</returns>
        public static IServiceCollection AddIdentityModule(this IServiceCollection services, string connectionString, IConfiguration configuration)
        {
            // 1. 注册 Identity 模块数据库上下文
            services.AddModuleDbContext<IdentityDbContext>(connectionString);

            // 2. 注册其他服务
            return services.AddIdentityModuleCore<IdentityDbContext>(configuration);
        }

        /// <summary>
        /// 注册完整的身份认证模块（使用自定义配置）
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <param name="optionsAction">数据库上下文配置选项</param>
        /// <param name="configuration">配置对象</param>
        /// <returns>服务集合</returns>
        public static IServiceCollection AddIdentityModule(
            this IServiceCollection services,
            Action<DbContextOptionsBuilder> optionsAction,
            IConfiguration configuration)
        {
            // 1. 注册 Identity 模块数据库上下文
            services.AddModuleDbContext<IdentityDbContext>(optionsAction);

            // 2. 注册其他服务
            return services.AddIdentityModuleCore<IdentityDbContext>(configuration);
        }

        /// <summary>
        /// 注册完整的身份认证模块（使用现有数据库上下文）
        /// </summary>
        /// <typeparam name="TContext">数据库上下文类型</typeparam>
        /// <param name="services">服务集合</param>
        /// <param name="configuration">配置对象</param>
        /// <returns>服务集合</returns>
        public static IServiceCollection AddIdentityModule<TContext>(this IServiceCollection services, IConfiguration configuration)
            where TContext : DbContext
        {
            // 注册其他服务
            return services.AddIdentityModuleCore<TContext>(configuration);
        }

        /// <summary>
        /// 注册身份认证模块核心服务
        /// </summary>
        /// <typeparam name="TContext">数据库上下文类型</typeparam>
        /// <param name="services">服务集合</param>
        /// <param name="configuration">配置对象</param>
        /// <returns>服务集合</returns>
        private static IServiceCollection AddIdentityModuleCore<TContext>(this IServiceCollection services, IConfiguration configuration)
            where TContext : DbContext
        {
            // 0. 注册配置设置
            services.Configure<IdentitySettings>(configuration.GetSection("IdentitySettings"));

            // 1. 配置ASP.NET Core Identity
            services.AddIdentity<User, Role>(options =>
            {
                // 密码配置
                options.Password.RequireDigit = true;              // 需要数字
                options.Password.RequireLowercase = true;          // 需要小写字母
                options.Password.RequireUppercase = true;          // 需要大写字母
                options.Password.RequireNonAlphanumeric = false;   // 不需要特殊字符
                options.Password.RequiredLength = 6;               // 最小长度
                options.Password.RequiredUniqueChars = 1;          // 最少不同字符数

                // 用户配置
                options.User.RequireUniqueEmail = true;            // 邮箱唯一

                // 锁定配置
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);  // 锁定时长
                options.Lockout.MaxFailedAccessAttempts = 5;                       // 最大失败次数
                options.Lockout.AllowedForNewUsers = true;                         // 新用户启用锁定

                // 登录配置
                options.SignIn.RequireConfirmedEmail = false;      // 不需要确认邮箱
                options.SignIn.RequireConfirmedPhoneNumber = false; // 不需要确认手机号
            })
            .AddEntityFrameworkStores<TContext>()  // 使用泛型参数
            .AddDefaultTokenProviders();

            // 2. 注册权限系统
            services.AddIdentityPermissions();

            // 3. 注册权限服务
            services.AddScoped<IPermissionService, PermissionService>();

            // 4. 注册JWT服务
            services.AddScoped<IJwtService, JwtService>();

            // 5. 注册权限管理器
            services.AddSingleton<IPermissionManager, PermissionManager>();

            // 6. 注册认证服务
            services.AddScoped<IAuthService, AuthService>();

            // 7. 注册审计日志服务
            services.AddScoped<IAuditLogService, AuditLogService>();

            return services;
        }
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