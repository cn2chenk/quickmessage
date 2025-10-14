using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuickMessage.Infrastructure.Database;
using QuickMessage.Modules.Identity.Data;
using QuickMessage.Modules.Identity.Models;

namespace QuickMessage.Infrastructure.Data;

/// <summary>
/// 数据库种子数据初始化器
/// </summary>
public static class SeedData
{
    /// <summary>
    /// 初始化数据库和种子数据
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            // 1. 获取数据库上下文
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // 2. 确保数据库已创建
            logger.LogInformation("开始创建数据库...");
            await context.Database.EnsureCreatedAsync();
            logger.LogInformation("数据库创建完成");

            // 3. 检查是否已有数据
            if (await context.Set<Role>().AnyAsync())
            {
                logger.LogInformation("数据库已包含数据，跳过种子数据初始化");
                return;
            }

            // 4. 初始化角色
            logger.LogInformation("开始初始化角色数据...");
            await SeedRolesAsync(serviceProvider);
            logger.LogInformation("角色数据初始化完成");

            // 5. 初始化用户
            logger.LogInformation("开始初始化用户数据...");
            await SeedUsersAsync(serviceProvider);
            logger.LogInformation("用户数据初始化完成");

            // 6. 初始化审计日志
            logger.LogInformation("开始初始化审计日志...");
            await SeedAuditLogsAsync(serviceProvider);
            logger.LogInformation("审计日志初始化完成");

            logger.LogInformation("所有种子数据初始化完成");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "初始化种子数据时发生错误");
            throw;
        }
    }

    /// <summary>
    /// 初始化角色数据
    /// </summary>
    private static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<Role>>();
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

        var roles = new[]
        {
            new Role
            {
                Name = "Admin",
                DisplayName = "系统管理员",
                Description = "系统管理员角色，拥有所有权限",
                Icon = "fas fa-user-shield",
                Color = "#dc3545",
                IsBuiltIn = true,
                IsEnabled = true,
                IsDefault = false,
                RoleType = 2, // 系统角色
                Level = 100,
                Sort = 1,
                Permissions = @"[
                    ""identity.users.view"",
                    ""identity.users.create"",
                    ""identity.users.edit"",
                    ""identity.users.delete"",
                    ""identity.roles.view"",
                    ""identity.roles.create"",
                    ""identity.roles.edit"",
                    ""identity.roles.delete"",
                    ""identity.permissions.view"",
                    ""identity.permissions.assign"",
                    ""system.settings.view"",
                    ""system.settings.edit""
                ]"
            },
            new Role
            {
                Name = "User",
                DisplayName = "普通用户",
                Description = "普通用户角色，拥有基本权限",
                Icon = "fas fa-user",
                Color = "#007bff",
                IsBuiltIn = true,
                IsEnabled = true,
                IsDefault = true, // 新用户默认角色
                RoleType = 0, // 普通角色
                Level = 10,
                Sort = 2,
                Permissions = @"[
                    ""identity.profile.view"",
                    ""identity.profile.edit""
                ]"
            },
            new Role
            {
                Name = "Manager",
                DisplayName = "管理员",
                Description = "部门管理员角色，拥有部分管理权限",
                Icon = "fas fa-user-tie",
                Color = "#ffc107",
                IsBuiltIn = true,
                IsEnabled = true,
                IsDefault = false,
                RoleType = 1, // 管理角色
                Level = 50,
                Sort = 3,
                Permissions = @"[
                    ""identity.users.view"",
                    ""identity.users.create"",
                    ""identity.users.edit"",
                    ""identity.roles.view"",
                    ""identity.profile.view"",
                    ""identity.profile.edit""
                ]"
            },
            new Role
            {
                Name = "Guest",
                DisplayName = "访客",
                Description = "访客角色，只有查看权限",
                Icon = "fas fa-eye",
                Color = "#6c757d",
                IsBuiltIn = true,
                IsEnabled = true,
                IsDefault = false,
                RoleType = 0, // 普通角色
                Level = 1,
                Sort = 4,
                Permissions = @"[
                    ""identity.profile.view""
                ]"
            }
        };

        foreach (var role in roles)
        {
            var existingRole = await roleManager.FindByNameAsync(role.Name);
            if (existingRole == null)
            {
                var result = await roleManager.CreateAsync(role);
                if (result.Succeeded)
                {
                    logger.LogInformation("创建角色成功: {RoleName}", role.DisplayName);
                }
                else
                {
                    logger.LogWarning("创建角色失败: {RoleName}, 错误: {Errors}",
                        role.DisplayName,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    /// <summary>
    /// 初始化用户数据
    /// </summary>
    private static async Task SeedUsersAsync(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

        var users = new[]
        {
            new
            {
                User = new User
                {
                    UserName = "admin",
                    Email = "admin@quickmessage.com",
                    RealName = "系统管理员",
                    EmailConfirmed = true,
                    IsEnabled = true,
                    IsEmailVerified = true,
                    PhoneNumber = "13800138000",
                    Gender = 1,
                    Department = "技术部",
                    Position = "系统管理员",
                    Remark = "系统默认管理员账户"
                },
                Password = "Admin123!",
                Roles = new[] { "Admin" }
            },
            new
            {
                User = new User
                {
                    UserName = "manager",
                    Email = "manager@quickmessage.com",
                    RealName = "部门管理员",
                    EmailConfirmed = true,
                    IsEnabled = true,
                    IsEmailVerified = true,
                    PhoneNumber = "13800138001",
                    Gender = 1,
                    Department = "业务部",
                    Position = "部门经理",
                    Remark = "部门管理员测试账户"
                },
                Password = "Manager123!",
                Roles = new[] { "Manager" }
            },
            new
            {
                User = new User
                {
                    UserName = "user",
                    Email = "user@quickmessage.com",
                    RealName = "普通用户",
                    EmailConfirmed = true,
                    IsEnabled = true,
                    IsEmailVerified = true,
                    PhoneNumber = "13800138002",
                    Gender = 2,
                    Department = "业务部",
                    Position = "职员",
                    Remark = "普通用户测试账户"
                },
                Password = "User123!",
                Roles = new[] { "User" }
            },
            new
            {
                User = new User
                {
                    UserName = "guest",
                    Email = "guest@quickmessage.com",
                    RealName = "访客",
                    EmailConfirmed = true,
                    IsEnabled = true,
                    IsEmailVerified = true,
                    Remark = "访客测试账户"
                },
                Password = "Guest123!",
                Roles = new[] { "Guest" }
            }
        };

        foreach (var userData in users)
        {
            var existingUser = await userManager.FindByNameAsync(userData.User.UserName);
            if (existingUser == null)
            {
                var result = await userManager.CreateAsync(userData.User, userData.Password);
                if (result.Succeeded)
                {
                    logger.LogInformation("创建用户成功: {UserName} ({RealName})",
                        userData.User.UserName,
                        userData.User.RealName);

                    // 分配角色
                    foreach (var roleName in userData.Roles)
                    {
                        var roleResult = await userManager.AddToRoleAsync(userData.User, roleName);
                        if (roleResult.Succeeded)
                        {
                            logger.LogInformation("为用户 {UserName} 分配角色 {RoleName} 成功",
                                userData.User.UserName,
                                roleName);
                        }
                        else
                        {
                            logger.LogWarning("为用户 {UserName} 分配角色 {RoleName} 失败: {Errors}",
                                userData.User.UserName,
                                roleName,
                                string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                        }
                    }
                }
                else
                {
                    logger.LogWarning("创建用户失败: {UserName}, 错误: {Errors}",
                        userData.User.UserName,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    /// <summary>
    /// 初始化审计日志数据
    /// </summary>
    private static async Task SeedAuditLogsAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

        var auditLogs = new[]
        {
            new AuditLog
            {
                Id = IdGenerator.AuditLogId(),
                Action = AuditLogActions.SystemStartup,
                Description = "系统初始化启动",
                Module = "System",
                Result = AuditLogResults.Success,
                IsSystemOperation = true,
                CreatedAt = DateTime.UtcNow
            },
            new AuditLog
            {
                Id = IdGenerator.AuditLogId(),
                Action = AuditLogActions.DataImport,
                Description = "初始化种子数据",
                Module = "Identity",
                EntityType = "User",
                Result = AuditLogResults.Success,
                IsSystemOperation = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.AuditLogs.AddRange(auditLogs);
        await context.SaveChangesAsync();

        logger.LogInformation("添加了 {Count} 条初始审计日志", auditLogs.Length);
    }

    /// <summary>
    /// 重置数据库（危险操作，仅用于开发环境）
    /// </summary>
    public static async Task ResetDatabaseAsync(IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        logger.LogWarning("开始重置数据库...");

        // 删除数据库
        await context.Database.EnsureDeletedAsync();
        logger.LogInformation("数据库已删除");

        // 重新初始化
        await InitializeAsync(serviceProvider);
        logger.LogInformation("数据库重置完成");
    }

    /// <summary>
    /// 检查数据库连接
    /// </summary>
    public static async Task<bool> CheckDatabaseConnectionAsync(IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            await context.Database.CanConnectAsync();
            logger.LogInformation("数据库连接检查成功");
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "数据库连接检查失败");
            return false;
        }
    }

    /// <summary>
    /// 获取数据库统计信息
    /// </summary>
    public static async Task<DatabaseStatistics> GetDatabaseStatisticsAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        var stats = new DatabaseStatistics
        {
            TotalUsers = await context.Set<User>().CountAsync(),
            EnabledUsers = await context.Set<User>().CountAsync(u => u.IsEnabled),
            TotalRoles = await context.Set<Role>().CountAsync(),
            EnabledRoles = await context.Set<Role>().CountAsync(r => r.IsEnabled),
            TotalAuditLogs = await context.AuditLogs.CountAsync(),
            DatabaseCreated = await context.Database.CanConnectAsync()
        };

        return stats;
    }
}

/// <summary>
/// 数据库统计信息
/// </summary>
public class DatabaseStatistics
{
    /// <summary>
    /// 用户总数
    /// </summary>
    public int TotalUsers { get; set; }

    /// <summary>
    /// 启用的用户数
    /// </summary>
    public int EnabledUsers { get; set; }

    /// <summary>
    /// 角色总数
    /// </summary>
    public int TotalRoles { get; set; }

    /// <summary>
    /// 启用的角色数
    /// </summary>
    public int EnabledRoles { get; set; }

    /// <summary>
    /// 审计日志总数
    /// </summary>
    public int TotalAuditLogs { get; set; }

    /// <summary>
    /// 数据库是否已创建
    /// </summary>
    public bool DatabaseCreated { get; set; }

    /// <summary>
    /// 输出统计信息
    /// </summary>
    public override string ToString()
    {
        return $"用户: {EnabledUsers}/{TotalUsers}, 角色: {EnabledRoles}/{TotalRoles}, 审计日志: {TotalAuditLogs}";
    }
}
