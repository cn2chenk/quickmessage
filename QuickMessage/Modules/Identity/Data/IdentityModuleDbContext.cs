using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuickMessage.Infrastructure.Database;
using QuickMessage.Modules.Identity.Models;

namespace QuickMessage.Modules.Identity.Data;

/// <summary>
/// Identity 模块配置器
/// 负责配置 Identity 模块的所有实体映射
/// 注意：这不是一个真正的 DbContext，只是一个配置提供者
/// </summary>
public class IdentityModuleDbContext : IModuleDbContext
{
    public string ModuleName => "Identity";
    public string ModuleVersion => "1.0.0";

    /// <summary>
    /// 配置模块的实体模型
    /// </summary>
    public void OnModuleModelCreating(ModelBuilder modelBuilder)
    {
        // 配置 Identity 表名（添加模块前缀）
        ConfigureIdentityTableNames(modelBuilder);

        // 配置审计日志
        ConfigureAuditLogs(modelBuilder);

        // 配置用户扩展属性
        ConfigureUserExtensions(modelBuilder);

        // 配置角色扩展属性
        ConfigureRoleExtensions(modelBuilder);
    }

    /// <summary>
    /// 配置 Identity 表名
    /// </summary>
    private void ConfigureIdentityTableNames(ModelBuilder modelBuilder)
    {
        // 用户表
        modelBuilder.Entity<User>()
            .ToTable("Identity_Users");

        // 角色表
        modelBuilder.Entity<Role>()
            .ToTable("Identity_Roles");

        // Identity 关联表
        modelBuilder.Entity<IdentityUserRole<string>>()
            .ToTable("Identity_UserRoles");

        modelBuilder.Entity<IdentityUserClaim<string>>()
            .ToTable("Identity_UserClaims");

        modelBuilder.Entity<IdentityUserLogin<string>>()
            .ToTable("Identity_UserLogins");

        modelBuilder.Entity<IdentityUserToken<string>>()
            .ToTable("Identity_UserTokens");

        modelBuilder.Entity<IdentityRoleClaim<string>>()
            .ToTable("Identity_RoleClaims");
    }

    /// <summary>
    /// 配置审计日志实体
    /// </summary>
    private void ConfigureAuditLogs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("Identity_AuditLogs");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasMaxLength(50).ValueGeneratedOnAdd();
            entity.Property(e => e.UserId).HasMaxLength(50).IsRequired(false);
            entity.Property(e => e.UserName).HasMaxLength(256).IsRequired(false);
            entity.Property(e => e.Action).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000).IsRequired(false);
            entity.Property(e => e.Module).HasMaxLength(50).IsRequired();
            entity.Property(e => e.EntityType).HasMaxLength(100).IsRequired(false);
            entity.Property(e => e.EntityId).HasMaxLength(50).IsRequired(false);
            entity.Property(e => e.Result).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ErrorMessage).HasMaxLength(2000).IsRequired(false);
            entity.Property(e => e.IpAddress).HasMaxLength(45).IsRequired(false);
            entity.Property(e => e.UserAgent).HasMaxLength(500).IsRequired(false);
            entity.Property(e => e.RequestPath).HasMaxLength(500).IsRequired(false);
            entity.Property(e => e.RequestMethod).HasMaxLength(10).IsRequired(false);
            entity.Property(e => e.Duration).IsRequired(false);
            entity.Property(e => e.OldValues).IsRequired(false);
            entity.Property(e => e.NewValues).IsRequired(false);
            entity.Property(e => e.Properties).IsRequired(false);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.IsSensitive).IsRequired();
            entity.Property(e => e.IsSystemOperation).IsRequired();

            // 索引
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Action);
            entity.HasIndex(e => e.Module);
            entity.HasIndex(e => e.EntityType);
            entity.HasIndex(e => e.Result);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => new { e.Module, e.CreatedAt });
        });
    }

    /// <summary>
    /// 配置用户扩展属性
    /// </summary>
    private void ConfigureUserExtensions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.RealName).HasMaxLength(100).IsRequired(false);
            entity.Property(e => e.Avatar).HasMaxLength(500).IsRequired(false);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20).IsRequired(false);
            entity.Property(e => e.Gender).IsRequired(false);
            entity.Property(e => e.Birthday).IsRequired(false);
            entity.Property(e => e.Department).HasMaxLength(100).IsRequired(false);
            entity.Property(e => e.Position).HasMaxLength(100).IsRequired(false);
            entity.Property(e => e.Address).HasMaxLength(500).IsRequired(false);
            entity.Property(e => e.Remark).HasMaxLength(500).IsRequired(false);
            entity.Property(e => e.IsEnabled).IsRequired();
            entity.Property(e => e.IsEmailVerified).IsRequired();
            entity.Property(e => e.IsPhoneVerified).IsRequired();
            entity.Property(e => e.ExtraPermissions).IsRequired();
            entity.Property(e => e.Preferences).IsRequired(false);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired(false);
            entity.Property(e => e.LastLoginAt).IsRequired(false);
            entity.Property(e => e.LastLoginIp).HasMaxLength(45).IsRequired(false);

            // 索引
            entity.HasIndex(e => e.RealName);
            entity.HasIndex(e => e.IsEnabled);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => e.LastLoginAt);
        });
    }

    /// <summary>
    /// 配置角色扩展属性
    /// </summary>
    private void ConfigureRoleExtensions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.Property(e => e.DisplayName).HasMaxLength(100).IsRequired(false);
            entity.Property(e => e.Description).HasMaxLength(500).IsRequired(false);
            entity.Property(e => e.RoleType).IsRequired(false);
            entity.Property(e => e.Level).IsRequired(false);
            entity.Property(e => e.Sort).IsRequired(false);
            entity.Property(e => e.Icon).HasMaxLength(100).IsRequired(false);
            entity.Property(e => e.Color).HasMaxLength(20).IsRequired(false);
            entity.Property(e => e.IsBuiltIn).IsRequired();
            entity.Property(e => e.IsEnabled).IsRequired();
            entity.Property(e => e.IsDefault).IsRequired();
            entity.Property(e => e.MaxUserCount).IsRequired(false);
            entity.Property(e => e.Permissions).IsRequired();
            entity.Property(e => e.ExtendedProperties).IsRequired(false);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired(false);
            entity.Property(e => e.CreatedBy).HasMaxLength(50).IsRequired(false);
            entity.Property(e => e.UpdatedBy).HasMaxLength(50).IsRequired(false);

            // 索引
            entity.HasIndex(e => e.DisplayName);
            entity.HasIndex(e => e.RoleType);
            entity.HasIndex(e => e.Level);
            entity.HasIndex(e => e.Sort);
            entity.HasIndex(e => e.IsBuiltIn);
            entity.HasIndex(e => e.IsEnabled);
            entity.HasIndex(e => e.CreatedAt);
        });
    }
}
