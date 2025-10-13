using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuickMessage.Infrastructure.Common.Utils;
using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.DTOs.AuditLog;
using System.Security.Claims;
using System.Text.Json;

namespace QuickMessage.Modules.Identity.Services
{
    /// <summary>
    /// 审计日志服务实现
    /// 提供审计日志的记录和查询功能
    /// </summary>
    public class AuditLogService : IAuditLogService
    {
        private readonly ILogger<AuditLogService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public AuditLogService(
            ILogger<AuditLogService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        /// <summary>
        /// 记录审计日志
        /// </summary>
        public Task<string> LogAsync(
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
            object? properties = null)
        {
            try
            {
                var auditLog = new AuditLog
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = userId,
                    UserName = userName,
                    Action = action,
                    Description = description,
                    Module = module,
                    EntityType = entityType,
                    EntityId = entityId,
                    OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
                    NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null,
                    Result = result,
                    ErrorMessage = errorMessage,
                    IpAddress = ipAddress,
                    UserAgent = userAgent,
                    RequestPath = requestPath,
                    RequestMethod = requestMethod,
                    Duration = duration,
                    CreatedAt = DateTimeUtils.Now,
                    IsSensitive = isSensitive,
                    IsSystemOperation = isSystemOperation,
                    Properties = properties != null ? JsonSerializer.Serialize(properties) : null
                };

                // 异步保存到数据库
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await SaveAuditLogAsync(auditLog);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "保存审计日志时发生错误");
                    }
                });

                return Task.FromResult(auditLog.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "记录审计日志时发生错误");
                return Task.FromResult(string.Empty);
            }
        }

        /// <summary>
        /// 记录成功操作日志
        /// </summary>
        public async Task<string> LogSuccessAsync(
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
            object? properties = null)
        {
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = user?.FindFirstValue(ClaimTypes.Name);

            ExtractHttpContextInfo(httpContext, out var ipAddress, out var userAgent, out var requestPath, out var requestMethod);

            return await LogAsync(
                action: action,
                description: description,
                module: module,
                result: AuditLogResults.Success,
                userId: userId,
                userName: userName,
                entityType: entityType,
                entityId: entityId,
                oldValues: oldValues,
                newValues: newValues,
                ipAddress: ipAddress,
                userAgent: userAgent,
                requestPath: requestPath,
                requestMethod: requestMethod,
                duration: duration,
                isSensitive: isSensitive,
                properties: properties);
        }

        /// <summary>
        /// 记录失败操作日志
        /// </summary>
        public async Task<string> LogFailureAsync(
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
            object? properties = null)
        {
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = user?.FindFirstValue(ClaimTypes.Name);

            ExtractHttpContextInfo(httpContext, out var ipAddress, out var userAgent, out var requestPath, out var requestMethod);

            return await LogAsync(
                action: action,
                description: description,
                module: module,
                result: AuditLogResults.Failed,
                userId: userId,
                userName: userName,
                entityType: entityType,
                entityId: entityId,
                errorMessage: errorMessage,
                ipAddress: ipAddress,
                userAgent: userAgent,
                requestPath: requestPath,
                requestMethod: requestMethod,
                duration: duration,
                isSensitive: isSensitive,
                properties: properties);
        }

        /// <summary>
        /// 记录登录日志
        /// </summary>
        public async Task<string> LogLoginAsync(
            string userName,
            bool success,
            string? errorMessage = null,
            string? ipAddress = null,
            string? userAgent = null)
        {
            return await LogAsync(
                action: success ? AuditLogActions.Login : AuditLogActions.LoginFailed,
                description: success ? $"用户 {userName} 登录成功" : $"用户 {userName} 登录失败",
                module: "Identity",
                result: success ? AuditLogResults.Success : AuditLogResults.Failed,
                userName: userName,
                errorMessage: errorMessage,
                ipAddress: ipAddress,
                userAgent: userAgent,
                isSensitive: true);
        }

        /// <summary>
        /// 记录登出日志
        /// </summary>
        public async Task<string> LogLogoutAsync(
            string userId,
            string userName,
            string? ipAddress = null)
        {
            return await LogAsync(
                action: AuditLogActions.Logout,
                description: $"用户 {userName} 登出",
                module: "Identity",
                result: AuditLogResults.Success,
                userId: userId,
                userName: userName,
                ipAddress: ipAddress,
                isSensitive: true);
        }

        /// <summary>
        /// 记录密码变更日志
        /// </summary>
        public async Task<string> LogPasswordChangeAsync(
            string userId,
            string userName,
            bool success,
            string? errorMessage = null,
            string? ipAddress = null)
        {
            return await LogAsync(
                action: AuditLogActions.PasswordChanged,
                description: success ? $"用户 {userName} 修改密码成功" : $"用户 {userName} 修改密码失败",
                module: "Identity",
                result: success ? AuditLogResults.Success : AuditLogResults.Failed,
                userId: userId,
                userName: userName,
                entityType: "User",
                entityId: userId,
                errorMessage: errorMessage,
                ipAddress: ipAddress,
                isSensitive: true);
        }

        /// <summary>
        /// 记录权限检查日志
        /// </summary>
        public async Task<string> LogPermissionCheckAsync(
            string userId,
            string userName,
            string permission,
            bool hasPermission,
            string? ipAddress = null)
        {
            return await LogAsync(
                action: AuditLogActions.CheckPermission,
                description: $"用户 {userName} 检查权限 {permission}，结果: {(hasPermission ? "通过" : "拒绝")}",
                module: "Identity",
                result: hasPermission ? AuditLogResults.Success : AuditLogResults.Failed,
                userId: userId,
                userName: userName,
                properties: new { permission, hasPermission });
        }

        /// <summary>
        /// 获取审计日志列表
        /// </summary>
        public async Task<(List<AuditLog> logs, int totalCount)> GetAuditLogsAsync(
            int page = 1,
            int pageSize = 20,
            string? userId = null,
            string? action = null,
            string? module = null,
            string? result = null,
            DateTime? startTime = null,
            DateTime? endTime = null)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();

                var query = dbContext.Set<AuditLog>().AsQueryable();

                // 应用过滤条件
                if (!string.IsNullOrWhiteSpace(userId))
                {
                    query = query.Where(l => l.UserId == userId);
                }

                if (!string.IsNullOrWhiteSpace(action))
                {
                    query = query.Where(l => l.Action == action);
                }

                if (!string.IsNullOrWhiteSpace(module))
                {
                    query = query.Where(l => l.Module == module);
                }

                if (!string.IsNullOrWhiteSpace(result))
                {
                    query = query.Where(l => l.Result == result);
                }

                if (startTime.HasValue)
                {
                    query = query.Where(l => l.CreatedAt >= startTime.Value);
                }

                if (endTime.HasValue)
                {
                    query = query.Where(l => l.CreatedAt <= endTime.Value);
                }

                var totalCount = await query.CountAsync();

                var logs = await query
                    .OrderByDescending(l => l.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return (logs, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取审计日志列表时发生错误");
                return (new List<AuditLog>(), 0);
            }
        }

        /// <summary>
        /// 获取审计日志详情
        /// </summary>
        public async Task<AuditLog?> GetAuditLogAsync(string id)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();

                return await dbContext.Set<AuditLog>()
                    .FirstOrDefaultAsync(l => l.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"获取审计日志详情时发生错误，LogId: {id}");
                return null;
            }
        }

        /// <summary>
        /// 删除审计日志
        /// </summary>
        public async Task<bool> DeleteAuditLogAsync(string id)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();

                var log = await dbContext.Set<AuditLog>()
                    .FirstOrDefaultAsync(l => l.Id == id);

                if (log == null)
                {
                    return false;
                }

                dbContext.Set<AuditLog>().Remove(log);
                await dbContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"删除审计日志时发生错误，LogId: {id}");
                return false;
            }
        }

        /// <summary>
        /// 批量删除审计日志
        /// </summary>
        public async Task<int> DeleteAuditLogsAsync(List<string> ids)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();

                var logs = await dbContext.Set<AuditLog>()
                    .Where(l => ids.Contains(l.Id))
                    .ToListAsync();

                if (!logs.Any())
                {
                    return 0;
                }

                dbContext.Set<AuditLog>().RemoveRange(logs);
                await dbContext.SaveChangesAsync();

                return logs.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量删除审计日志时发生错误");
                return 0;
            }
        }

        /// <summary>
        /// 清理过期审计日志
        /// </summary>
        public async Task<int> CleanupExpiredLogsAsync(int retentionDays = 90)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();

                var cutoffDate = DateTimeUtils.Now.AddDays(-retentionDays);

                var expiredLogs = await dbContext.Set<AuditLog>()
                    .Where(l => l.CreatedAt < cutoffDate && !l.IsSensitive) // 保留敏感日志
                    .ToListAsync();

                if (!expiredLogs.Any())
                {
                    return 0;
                }

                dbContext.Set<AuditLog>().RemoveRange(expiredLogs);
                await dbContext.SaveChangesAsync();

                _logger.LogInformation($"清理了 {expiredLogs.Count} 条过期审计日志");
                return expiredLogs.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清理过期审计日志时发生错误");
                return 0;
            }
        }

        /// <summary>
        /// 获取审计日志统计信息
        /// </summary>
        public async Task<QuickMessage.Modules.Identity.DTOs.AuditLog.AuditLogStatistics> GetStatisticsAsync(
            DateTime? startTime = null,
            DateTime? endTime = null)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();

                var query = dbContext.Set<AuditLog>().AsQueryable();

                if (startTime.HasValue)
                {
                    query = query.Where(l => l.CreatedAt >= startTime.Value);
                }

                if (endTime.HasValue)
                {
                    query = query.Where(l => l.CreatedAt <= endTime.Value);
                }

                var statistics = new QuickMessage.Modules.Identity.DTOs.AuditLog.AuditLogStatistics
                {
                    TotalCount = await query.CountAsync(),
                    SuccessCount = await query.CountAsync(l => l.Result == AuditLogResults.Success),
                    FailureCount = await query.CountAsync(l => l.Result == AuditLogResults.Failed),
                    WarningCount = await query.CountAsync(l => l.Result == AuditLogResults.Warning),
                    SensitiveCount = await query.CountAsync(l => l.IsSensitive),
                    SystemOperationCount = await query.CountAsync(l => l.IsSystemOperation)
                };

                // 按模块统计
                statistics.ModuleStatistics = await query
                    .GroupBy(l => l.Module)
                    .Select(g => new { Module = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(g => g.Module, g => g.Count);

                // 按操作类型统计
                statistics.ActionStatistics = await query
                    .GroupBy(l => l.Action)
                    .Select(g => new { Action = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(g => g.Action, g => g.Count);

                // 按用户统计（前10名）
                statistics.UserStatistics = await query
                    .Where(l => !string.IsNullOrWhiteSpace(l.UserName))
                    .GroupBy(l => l.UserName!)
                    .Select(g => new { UserName = g.Key, Count = g.Count() })
                    .OrderByDescending(g => g.Count)
                    .Take(10)
                    .ToDictionaryAsync(g => g.UserName, g => g.Count);

                // 按日期统计（最近30天）
                var startDate = startTime ?? DateTimeUtils.Now.AddDays(-30);
                statistics.DailyStatistics = await query
                    .Where(l => l.CreatedAt >= startDate)
                    .GroupBy(l => l.CreatedAt.Date)
                    .Select(g => new { Date = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(g => g.Date, g => g.Count);

                return statistics;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取审计日志统计信息时发生错误");
                return new QuickMessage.Modules.Identity.DTOs.AuditLog.AuditLogStatistics();
            }
        }

        /// <summary>
        /// 保存审计日志到数据库
        /// </summary>
        private async Task SaveAuditLogAsync(AuditLog auditLog)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();

            await dbContext.Set<AuditLog>().AddAsync(auditLog);
            await dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// 从HTTP上下文中提取信息
        /// </summary>
        private void ExtractHttpContextInfo(
            HttpContext? httpContext,
            out string? ipAddress,
            out string? userAgent,
            out string? requestPath,
            out string? requestMethod)
        {
            ipAddress = null;
            userAgent = null;
            requestPath = null;
            requestMethod = null;

            if (httpContext != null)
            {
                ipAddress = httpContext.Connection.RemoteIpAddress?.ToString();
                userAgent = httpContext.Request.Headers["User-Agent"].ToString();
                requestPath = httpContext.Request.Path;
                requestMethod = httpContext.Request.Method;
            }
        }
    }
}