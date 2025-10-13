using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace QuickMessage.Infrastructure.Database;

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
    public static IServiceCollection AddModuleDbContext<TModuleContext>(this IServiceCollection services, Action<DbContextOptionsBuilder>? optionsAction = null) where TModuleContext : DbContext, IModuleDbContext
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
    public static IServiceCollection AddModuleDbContext<TModuleContext>(this IServiceCollection services, string connectionString) where TModuleContext : DbContext, IModuleDbContext
    {
        return services.AddModuleDbContext<TModuleContext>(options =>
        {
            options.UseSqlite(connectionString);
        });
    }
}

