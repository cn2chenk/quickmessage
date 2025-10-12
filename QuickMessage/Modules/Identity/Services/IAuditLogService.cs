using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.DTOs.AuditLog;
using System.Security.Claims;

namespace QuickMessage.Modules.Identity.Services
{
    /// <summary>
    /// 审计日志服务接口
    /// 提供审计日志的记录和查询功能
    /// </summary>
    public interface IAuditLogService
    {
        /// <summary>
        /// 记录审计日志
        /// </summary>
        /// <param name="action">操作类型</param>
        /// <param name="description">操作描述</param>
        /// <param name="module">操作模块</param>
        /// <param name="result">操作结果</param>
        /// <param name="userId">操作用户ID</param>
        /// <param name="userName">操作用户名</param>
        /// <param name="entityType">实体类型</param>
        /// <param name="entityId">实体ID</param>
        /// <param name="oldValues">旧值</param>
        /// <param name="newValues">新值</param>
        /// <param name="errorMessage">错误信息</param>
        /// <param name="ipAddress">IP地址</param>
        /// <param name="userAgent">用户代理</param>
        /// <param name="requestPath">请求路径</param>
        /// <param name="requestMethod">请求方法</param>
        /// <param name="duration">操作耗时</param>
        /// <param name="isSensitive">是否为敏感操作</param>
        /// <param name="isSystemOperation">是否为系统操作</param>
        /// <param name="properties">额外属性</param>
        /// <returns>审计日志ID</returns>
        Task<string> LogAsync(
            string action,
            string description,
            string module,
            string result,
            string? userId = null,
            string? userName = null,
            string? entityType = null,
            string? entityId = null,
            object? oldValues = null,
            object? newValues = null,
            string? errorMessage = null,
            string? ipAddress = null,
            string? userAgent = null,
            string? requestPath = null,
            string? requestMethod = null,
            long? duration = null,
            bool isSensitive = false,
            bool isSystemOperation = false,
            object? properties = null);

        /// <summary>
        /// 记录成功操作日志
        /// </summary>
        /// <param name="action">操作类型</param>
        /// <param name="description">操作描述</param>
        /// <param name="module">操作模块</param>
        /// <param name="user">当前用户</param>
        /// <param name="entityType">实体类型</param>
        /// <param name="entityId">实体ID</param>
        /// <param name="oldValues">旧值</param>
        /// <param name="newValues">新值</param>
        /// <param name="httpContext">HTTP上下文</param>
        /// <param name="duration">操作耗时</param>
        /// <param name="isSensitive">是否为敏感操作</param>
        /// <param name="properties">额外属性</param>
        /// <returns>审计日志ID</returns>
        Task<string> LogSuccessAsync(
            string action,
            string description,
            string module,
            ClaimsPrincipal? user = null,
            string? entityType = null,
            string? entityId = null,
            object? oldValues = null,
            object? newValues = null,
            HttpContext? httpContext = null,
            long? duration = null,
            bool isSensitive = false,
            object? properties = null);

        /// <summary>
        /// 记录失败操作日志
        /// </summary>
        /// <param name="action">操作类型</param>
        /// <param name="description">操作描述</param>
        /// <param name="module">操作模块</param>
        /// <param name="errorMessage">错误信息</param>
        /// <param name="user">当前用户</param>
        /// <param name="entityType">实体类型</param>
        /// <param name="entityId">实体ID</param>
        /// <param name="httpContext">HTTP上下文</param>
        /// <param name="duration">操作耗时</param>
        /// <param name="isSensitive">是否为敏感操作</param>
        /// <param name="properties">额外属性</param>
        /// <returns>审计日志ID</returns>
        Task<string> LogFailureAsync(
            string action,
            string description,
            string module,
            string errorMessage,
            ClaimsPrincipal? user = null,
            string? entityType = null,
            string? entityId = null,
            HttpContext? httpContext = null,
            long? duration = null,
            bool isSensitive = false,
            object? properties = null);

        /// <summary>
        /// 记录登录日志
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <param name="success">是否成功</param>
        /// <param name="errorMessage">错误信息</param>
        /// <param name="ipAddress">IP地址</param>
        /// <param name="userAgent">用户代理</param>
        /// <returns>审计日志ID</returns>
        Task<string> LogLoginAsync(
            string userName,
            bool success,
            string? errorMessage = null,
            string? ipAddress = null,
            string? userAgent = null);

        /// <summary>
        /// 记录登出日志
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="userName">用户名</param>
        /// <param name="ipAddress">IP地址</param>
        /// <returns>审计日志ID</returns>
        Task<string> LogLogoutAsync(
            string userId,
            string userName,
            string? ipAddress = null);

        /// <summary>
        /// 记录密码变更日志
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="userName">用户名</param>
        /// <param name="success">是否成功</param>
        /// <param name="errorMessage">错误信息</param>
        /// <param name="ipAddress">IP地址</param>
        /// <returns>审计日志ID</returns>
        Task<string> LogPasswordChangeAsync(
            string userId,
            string userName,
            bool success,
            string? errorMessage = null,
            string? ipAddress = null);

        /// <summary>
        /// 记录权限检查日志
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="userName">用户名</param>
        /// <param name="permission">权限名称</param>
        /// <param name="hasPermission">是否有权限</param>
        /// <param name="ipAddress">IP地址</param>
        /// <returns>审计日志ID</returns>
        Task<string> LogPermissionCheckAsync(
            string userId,
            string userName,
            string permission,
            bool hasPermission,
            string? ipAddress = null);

        /// <summary>
        /// 获取审计日志列表
        /// </summary>
        /// <param name="page">页码</param>
        /// <param name="pageSize">每页大小</param>
        /// <param name="userId">用户ID过滤</param>
        /// <param name="action">操作类型过滤</param>
        /// <param name="module">模块过滤</param>
        /// <param name="result">结果过滤</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>审计日志列表</returns>
        Task<(List<AuditLog> logs, int totalCount)> GetAuditLogsAsync(
            int page = 1,
            int pageSize = 20,
            string? userId = null,
            string? action = null,
            string? module = null,
            string? result = null,
            DateTime? startTime = null,
            DateTime? endTime = null);

        /// <summary>
        /// 获取审计日志详情
        /// </summary>
        /// <param name="id">日志ID</param>
        /// <returns>审计日志详情</returns>
        Task<AuditLog?> GetAuditLogAsync(string id);

        /// <summary>
        /// 删除审计日志
        /// </summary>
        /// <param name="id">日志ID</param>
        /// <returns>是否成功</returns>
        Task<bool> DeleteAuditLogAsync(string id);

        /// <summary>
        /// 批量删除审计日志
        /// </summary>
        /// <param name="ids">日志ID列表</param>
        /// <returns>删除数量</returns>
        Task<int> DeleteAuditLogsAsync(List<string> ids);

        /// <summary>
        /// 清理过期审计日志
        /// </summary>
        /// <param name="retentionDays">保留天数</param>
        /// <returns>删除数量</returns>
        Task<int> CleanupExpiredLogsAsync(int retentionDays = 90);

        /// <summary>
        /// 获取审计日志统计信息
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>统计信息</returns>
        Task<AuditLogStatistics> GetStatisticsAsync(
            DateTime? startTime = null,
            DateTime? endTime = null);
    }

}