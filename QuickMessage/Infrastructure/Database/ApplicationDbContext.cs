using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using QuickMessage.Infrastructure.Common.Utils;
using QuickMessage.Modules.Identity.Models;

namespace QuickMessage.Infrastructure.Database;

/// <summary>
/// 应用程序主数据库上下文
/// 集成所有模块的数据库上下文，并继承 IdentityDbContext 以支持 Identity
/// </summary>
public class ApplicationDbContext : IdentityDbContext<User, Role, string>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly List<IModuleDbContext> _moduleContexts;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IServiceProvider serviceProvider)
        : base(options)
    {
        _serviceProvider = serviceProvider;
        _moduleContexts = new List<IModuleDbContext>();
    }

    // Identity 模块的 DbSet
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;

    /// <summary>
    /// 配置模型创建
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. 首先调用基类，配置 Identity 基础表
        base.OnModelCreating(modelBuilder);

        // 2. 获取并注册所有模块上下文
        RegisterModuleContexts();

        // 3. 应用所有模块的模型配置
        foreach (var moduleContext in _moduleContexts)
        {
            moduleContext.OnModuleModelCreating(modelBuilder);
        }
    }

    /// <summary>
    /// 保存更改时自动设置审计字段
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetAuditFields();
        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 保存更改时自动设置审计字段
    /// </summary>
    public override int SaveChanges()
    {
        SetAuditFields();
        return base.SaveChanges();
    }

    /// <summary>
    /// 注册所有模块上下文
    /// </summary>
    private void RegisterModuleContexts()
    {
        using var scope = _serviceProvider.CreateScope();
        var moduleContexts = scope.ServiceProvider.GetServices<IModuleDbContext>();
        _moduleContexts.AddRange(moduleContexts);
    }

    /// <summary>
    /// 设置审计字段
    /// </summary>
    private void SetAuditFields()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is IAuditableEntity &&
                   (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var auditableEntity = (IAuditableEntity)entry.Entity;

            if (entry.State == EntityState.Added)
            {
                auditableEntity.CreatedAt = DateTimeUtils.Now;
            }
            else
            {
                auditableEntity.UpdatedAt = DateTimeUtils.Now;
            }
        }
    }
}