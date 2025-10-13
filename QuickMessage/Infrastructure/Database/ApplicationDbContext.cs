using Microsoft.EntityFrameworkCore;
using QuickMessage.Infrastructure.Common.Utils;

namespace QuickMessage.Infrastructure.Database;

/// <summary>
/// 应用程序主数据库上下文
/// 集成所有模块的数据库上下文
/// </summary>
public class ApplicationDbContext : DbContext
{
    private readonly IServiceProvider _serviceProvider;
    private readonly List<IModuleDbContext> _moduleContexts;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IServiceProvider serviceProvider) : base(options)
    {
        _serviceProvider = serviceProvider;
        _moduleContexts = new List<IModuleDbContext>();
    }

    /// <summary>
    /// 配置模型创建
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 获取并注册所有模块上下文
        RegisterModuleContexts();

        // 应用所有模块的模型配置
        foreach (var moduleContext in _moduleContexts)
        {
            moduleContext.OnModuleModelCreating(modelBuilder);
        }
    }

    /// <summary>
    /// 保存更改时自动设置审计字段
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>受影响的行数</returns>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // 自动设置审计字段
        SetAuditFields();

        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 保存更改时自动设置审计字段
    /// </summary>
    /// <returns>受影响的行数</returns>
    public override int SaveChanges()
    {
        // 自动设置审计字段
        SetAuditFields();

        return base.SaveChanges();
    }

    /// <summary>
    /// 注册所有模块上下文
    /// </summary>
    private void RegisterModuleContexts()
    {
        // 从服务容器中获取所有已注册的模块上下文
        using var scope = _serviceProvider.CreateScope();
        var moduleContexts = scope.ServiceProvider.GetServices<IModuleDbContext>();

        _moduleContexts.AddRange(moduleContexts);
    }

    /// <summary>
    /// 设置审计字段
    /// </summary>
    private void SetAuditFields()
    {
        var entries = ChangeTracker.Entries().Where(e => e.Entity is IAuditableEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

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
