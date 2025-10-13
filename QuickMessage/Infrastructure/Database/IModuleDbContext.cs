using Microsoft.EntityFrameworkCore;

namespace QuickMessage.Infrastructure.Database;

/// <summary>
/// 模块数据库上下文接口
/// 所有模块的数据库上下文都应该实现此接口
/// </summary>
public interface IModuleDbContext
{
    /// <summary>
    /// 配置模块的实体模型
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    void OnModuleModelCreating(ModelBuilder modelBuilder);
    
    /// <summary>
    /// 获取模块名称
    /// </summary>
    string ModuleName { get; }
    
    /// <summary>
    /// 获取模块版本
    /// </summary>
    string ModuleVersion { get; }
}