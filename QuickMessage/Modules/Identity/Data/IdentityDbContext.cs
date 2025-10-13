using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuickMessage.Infrastructure.Database;
using QuickMessage.Modules.Identity.Models;

namespace QuickMessage.Modules.Identity.Data;

/// <summary>
/// Identity 模块数据库上下文
/// 管理 Identity 相关的所有数据表
/// </summary>
public class IdentityDbContext : IdentityDbContext<User, Role, string>, IModuleDbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// 审计日志数据集
    /// </summary>
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;

    /// <summary>
    /// 模块名称
    /// </summary>
    public string ModuleName => "Identity";

    /// <summary>
    /// 模块版本
    /// </summary>
    public string ModuleVersion => "1.0.0";

    /// <summary>
    /// 配置模块的实体模型
    /// 此方法将被 ApplicationDbContext 调用
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    public void OnModuleModelCreating(ModelBuilder modelBuilder)
    {
        // 配置 Identity 基础表（必须调用，否则 Identity 表不会创建）
        base.OnModelCreating(modelBuilder);

        // 配置审计日志
        ConfigureAuditLogs(modelBuilder);

        // 配置用户扩展属性
        ConfigureUserExtensions(modelBuilder);

        // 配置角色扩展属性
        ConfigureRoleExtensions(modelBuilder);
    }

    /// <summary>
    /// 配置模型创建
    /// 注意：当使用 ApplicationDbContext 时，此方法不会被调用
    /// 仅在直接使用 IdentityDbContext 时才会调用
    /// </summary>
    /// <param name="builder">模型构建器</param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // 如果直接使用 IdentityDbContext（不通过 ApplicationDbContext），则调用模块配置
        OnModuleModelCreating(builder);
    }

    /// <summary>
    /// 配置审计日志实体
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    private void ConfigureAuditLogs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("Identity_AuditLogs"); // 添加模块前缀避免冲突

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .IsRequired(false);

            entity.Property(e => e.UserName)
                .HasMaxLength(256)
                .IsRequired(false);

            entity.Property(e => e.Action)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .IsRequired(false);

            entity.Property(e => e.Module)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.EntityType)
                .HasMaxLength(100)
                .IsRequired(false);

            entity.Property(e => e.EntityId)
                .HasMaxLength(50)
                .IsRequired(false);

            entity.Property(e => e.Result)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.ErrorMessage)
                .HasMaxLength(2000)
                .IsRequired(false);

            entity.Property(e => e.IpAddress)
                .HasMaxLength(45)
                .IsRequired(false);

            entity.Property(e => e.UserAgent)
                .HasMaxLength(500)
                .IsRequired(false);

            entity.Property(e => e.RequestPath)
                .HasMaxLength(500)
                .IsRequired(false);

            entity.Property(e => e.RequestMethod)
                .HasMaxLength(10)
                .IsRequired(false);

            entity.Property(e => e.Duration)
                .IsRequired(false);

            entity.Property(e => e.OldValues)
                .IsRequired(false);

            entity.Property(e => e.NewValues)
                .IsRequired(false);

            entity.Property(e => e.Properties)
                .IsRequired(false);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.IsSensitive)
                .IsRequired();

            entity.Property(e => e.IsSystemOperation)
                .IsRequired();

            // 创建索引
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
    /// <param name="modelBuilder">模型构建器</param>
    private void ConfigureUserExtensions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Identity_Users"); // 添加模块前缀

            // 配置扩展属性
            entity.Property(e => e.RealName)
                .HasMaxLength(100)
                .IsRequired(false);

            entity.Property(e => e.Avatar)
                .HasMaxLength(500)
                .IsRequired(false);

            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsRequired(false);

            entity.Property(e => e.Gender)
                .IsRequired(false);

            entity.Property(e => e.Birthday)
                .IsRequired(false);

            entity.Property(e => e.Department)
                .HasMaxLength(100)
                .IsRequired(false);

            entity.Property(e => e.Position)
                .HasMaxLength(100)
                .IsRequired(false);

            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsRequired(false);

            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .IsRequired(false);

            entity.Property(e => e.IsEnabled)
                .IsRequired();

            entity.Property(e => e.IsEmailVerified)
                .IsRequired();

            entity.Property(e => e.IsPhoneVerified)
                .IsRequired();

            entity.Property(e => e.ExtraPermissions)
                .IsRequired();

            entity.Property(e => e.Preferences)
                .IsRequired(false);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired(false);

            entity.Property(e => e.LastLoginAt)
                .IsRequired(false);

            // 创建索引
            entity.HasIndex(e => e.RealName);
            entity.HasIndex(e => e.IsEnabled);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => e.LastLoginAt);
        });
    }

    /// <summary>
    /// 配置角色扩展属性
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    private void ConfigureRoleExtensions(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Identity_Roles"); // 添加模块前缀

            // 配置扩展属性
            entity.Property(e => e.DisplayName)
                .HasMaxLength(100)
                .IsRequired(false);

            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            entity.Property(e => e.RoleType)
                .IsRequired(false);

            entity.Property(e => e.Level)
                .IsRequired(false);

            entity.Property(e => e.Sort)
                .IsRequired(false);

            entity.Property(e => e.Icon)
                .HasMaxLength(100)
                .IsRequired(false);

            entity.Property(e => e.Color)
                .HasMaxLength(20)
                .IsRequired(false);

            entity.Property(e => e.IsBuiltIn)
                .IsRequired();

            entity.Property(e => e.IsEnabled)
                .IsRequired();

            entity.Property(e => e.IsDefault)
                .IsRequired();

            entity.Property(e => e.MaxUserCount)
                .IsRequired(false);

            entity.Property(e => e.Permissions)
                .IsRequired();

            entity.Property(e => e.ExtendedProperties)
                .IsRequired(false);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired(false);

            // 创建索引
            entity.HasIndex(e => e.DisplayName);
            entity.HasIndex(e => e.RoleType);
            entity.HasIndex(e => e.Level);
            entity.HasIndex(e => e.Sort);
            entity.HasIndex(e => e.IsBuiltIn);
            entity.HasIndex(e => e.IsEnabled);
            entity.HasIndex(e => e.CreatedAt);
        });

        // 配置 Identity 关联表的表名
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
}