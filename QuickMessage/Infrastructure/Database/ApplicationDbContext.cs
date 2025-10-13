using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuickMessage.Infrastructure.Common.Utils;
using System.Reflection;

namespace QuickMessage.Infrastructure.Database;

/// <summary>
/// 应用程序主数据库上下文
/// 集成所有模块的数据库上下文
/// </summary>
public class ApplicationDbContext : DbContext
{
    private readonly IServiceProvider _serviceProvider;
    private readonly List<IModuleDbContext> _moduleContexts;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IServiceProvider serviceProvider)
        : base(options)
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

/// <summary>
/// 可审计实体接口
/// </summary>
public interface IAuditableEntity
{
    /// <summary>
    /// 创建时间
    /// </summary>
    DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// 更新时间
    /// </summary>
    DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// 模块数据库上下文扩展方法
/// </summary>
public static class ModuleDbContextExtensions
{
    /// <summary>
    /// 添加模块数据库上下文
    /// </summary>
    /// <typeparam name="TModuleContext">模块上下文类型</typeparam>
    /// <param name="services">服务集合</param>
    /// <param name="optionsAction">配置选项</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddModuleDbContext<TModuleContext>(
        this IServiceCollection services,
        Action<DbContextOptionsBuilder>? optionsAction = null)
        where TModuleContext : DbContext, IModuleDbContext
    {
        // 注册模块上下文
        if (optionsAction != null)
        {
            services.AddDbContext<TModuleContext>(optionsAction);
        }
        else
        {
            services.AddDbContext<TModuleContext>();
        }
        
        // 注册为模块上下文接口
        services.AddScoped<IModuleDbContext>(provider =>
            provider.GetRequiredService<TModuleContext>());
        
        return services;
    }

    /// <summary>
    /// 添加模块数据库上下文（使用相同的连接字符串）
    /// </summary>
    /// <typeparam name="TModuleContext">模块上下文类型</typeparam>
    /// <param name="services">服务集合</param>
    /// <param name="connectionString">连接字符串</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddModuleDbContext<TModuleContext>(
        this IServiceCollection services,
        string connectionString)
        where TModuleContext : DbContext, IModuleDbContext
    {
        return services.AddModuleDbContext<TModuleContext>(options =>
        {
            options.UseSqlite(connectionString);
        });
    }
}
