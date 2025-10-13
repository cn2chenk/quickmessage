using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickMessage.Infrastructure.Common.Models;
using QuickMessage.Infrastructure.Common.Utils;
using QuickMessage.Modules.Identity.Attributes;
using QuickMessage.Modules.Identity.DTOs.AuditLog;
using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.Permissions;
using QuickMessage.Modules.Identity.Services;
using System.Security.Claims;

namespace QuickMessage.Modules.Identity.Controllers
{
    /// <summary>
    /// 审计日志控制器
    /// 提供审计日志管理相关API
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;
        private readonly ILogger<AuditLogController> _logger;

        public AuditLogController(
            IAuditLogService auditLogService,
            ILogger<AuditLogController> logger)
        {
            _auditLogService = auditLogService ?? throw new ArgumentNullException(nameof(auditLogService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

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
        [HttpGet]
        [RequirePermission(IdentityPermissions.AuditLogs.View)]
        public async Task<IActionResult> GetAuditLogs(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? userId = null,
            [FromQuery] string? action = null,
            [FromQuery] string? module = null,
            [FromQuery] string? result = null,
            [FromQuery] DateTime? startTime = null,
            [FromQuery] DateTime? endTime = null)
        {
            try
            {
                var (logs, totalCount) = await _auditLogService.GetAuditLogsAsync(
                    page, pageSize, userId, action, module, result, startTime, endTime);

                var logDtos = logs.Select(log => new AuditLogDto
                {
                    Id = log.Id,
                    UserId = log.UserId,
                    UserName = log.UserName,
                    Action = log.Action,
                    Description = log.Description,
                    Module = log.Module,
                    EntityType = log.EntityType,
                    EntityId = log.EntityId,
                    Result = log.Result,
                    ErrorMessage = log.ErrorMessage,
                    IpAddress = log.IpAddress,
                    Duration = log.Duration,
                    CreatedAt = log.CreatedAt,
                    IsSensitive = log.IsSensitive,
                    IsSystemOperation = log.IsSystemOperation
                }).ToList();

                return Ok(ApiResponse<object>.Success(new
                {
                    data = logDtos,
                    pagination = new
                    {
                        page,
                        pageSize,
                        totalCount,
                        totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                    }
                }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取审计日志列表时发生错误");
                return StatusCode(500, ApiResponse.Failed("获取审计日志列表失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 获取审计日志详情
        /// </summary>
        /// <param name="id">日志ID</param>
        /// <returns>审计日志详情</returns>
        [HttpGet("{id}")]
        [RequirePermission(IdentityPermissions.AuditLogs.View)]
        public async Task<IActionResult> GetAuditLog(string id)
        {
            try
            {
                var log = await _auditLogService.GetAuditLogAsync(id);
                if (log == null)
                {
                    return NotFound(ApiResponse.Failed("审计日志不存在"));
                }

                var logDto = new AuditLogDetailDto
                {
                    Id = log.Id,
                    UserId = log.UserId,
                    UserName = log.UserName,
                    Action = log.Action,
                    Description = log.Description,
                    Module = log.Module,
                    EntityType = log.EntityType,
                    EntityId = log.EntityId,
                    OldValues = log.OldValues,
                    NewValues = log.NewValues,
                    Result = log.Result,
                    ErrorMessage = log.ErrorMessage,
                    IpAddress = log.IpAddress,
                    UserAgent = log.UserAgent,
                    RequestPath = log.RequestPath,
                    RequestMethod = log.RequestMethod,
                    Duration = log.Duration,
                    CreatedAt = log.CreatedAt,
                    IsSensitive = log.IsSensitive,
                    IsSystemOperation = log.IsSystemOperation,
                    Properties = log.Properties
                };

                return Ok(ApiResponse<AuditLogDetailDto>.Success(logDto));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"获取审计日志详情时发生错误，LogId: {id}");
                return StatusCode(500, ApiResponse.Failed("获取审计日志详情失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 删除审计日志
        /// </summary>
        /// <param name="id">日志ID</param>
        /// <returns>删除结果</returns>
        [HttpDelete("{id}")]
        [RequirePermission(IdentityPermissions.System.Admin)]
        public async Task<IActionResult> DeleteAuditLog(string id)
        {
            try
            {
                var result = await _auditLogService.DeleteAuditLogAsync(id);
                
                if (!result)
                {
                    return NotFound(ApiResponse.Failed("审计日志不存在"));
                }

                // 记录删除操作
                await _auditLogService.LogSuccessAsync(
                    action: AuditLogActions.DataDeleted,
                    description: $"删除审计日志，ID: {id}",
                    module: "Identity",
                    user: User,
                    entityType: "AuditLog",
                    entityId: id,
                    httpContext: HttpContext,
                    isSensitive: true);

                return Ok(ApiResponse.Success("审计日志删除成功"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"删除审计日志时发生错误，LogId: {id}");
                return StatusCode(500, ApiResponse.Failed("删除审计日志失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 批量删除审计日志
        /// </summary>
        /// <param name="request">批量删除请求</param>
        /// <returns>删除结果</returns>
        [HttpPost("batch-delete")]
        [RequirePermission(IdentityPermissions.System.Admin)]
        public async Task<IActionResult> BatchDeleteAuditLogs([FromBody] BatchDeleteAuditLogsRequest request)
        {
            try
            {
                if (request.LogIds == null || !request.LogIds.Any())
                {
                    return BadRequest(ApiResponse.Failed("请选择要删除的审计日志"));
                }

                var deletedCount = await _auditLogService.DeleteAuditLogsAsync(request.LogIds);

                // 记录批量删除操作
                await _auditLogService.LogSuccessAsync(
                    action: AuditLogActions.DataDeleted,
                    description: $"批量删除 {deletedCount} 条审计日志",
                    module: "Identity",
                    user: User,
                    entityType: "AuditLog",
                    httpContext: HttpContext,
                    isSensitive: true,
                    properties: new { deletedCount, logIds = request.LogIds });

                return Ok(ApiResponse<object>.Success(new { deletedCount }, $"成功删除 {deletedCount} 条审计日志"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量删除审计日志时发生错误");
                return StatusCode(500, ApiResponse.Failed("批量删除审计日志失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 清理过期审计日志
        /// </summary>
        /// <param name="request">清理请求</param>
        /// <returns>清理结果</returns>
        [HttpPost("cleanup")]
        [RequirePermission(IdentityPermissions.System.Admin)]
        public async Task<IActionResult> CleanupExpiredLogs([FromBody] CleanupAuditLogsRequest request)
        {
            try
            {
                var retentionDays = request.RetentionDays > 0 ? request.RetentionDays : 90;
                var deletedCount = await _auditLogService.CleanupExpiredLogsAsync(retentionDays);

                // 记录清理操作
                await _auditLogService.LogSuccessAsync(
                    action: AuditLogActions.DataDeleted,
                    description: $"清理 {retentionDays} 天前的过期审计日志",
                    module: "Identity",
                    user: User,
                    entityType: "AuditLog",
                    httpContext: HttpContext,
                    isSensitive: true,
                    properties: new { retentionDays, deletedCount });

                return Ok(ApiResponse<object>.Success(new { deletedCount }, $"成功清理 {deletedCount} 条过期审计日志"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清理过期审计日志时发生错误");
                return StatusCode(500, ApiResponse.Failed("清理过期审计日志失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 获取审计日志统计信息
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns>统计信息</returns>
        [HttpGet("statistics")]
        [RequirePermission(IdentityPermissions.AuditLogs.View)]
        public async Task<IActionResult> GetStatistics(
            [FromQuery] DateTime? startTime = null,
            [FromQuery] DateTime? endTime = null)
        {
            try
            {
                var statistics = await _auditLogService.GetStatisticsAsync(startTime, endTime);

                return Ok(ApiResponse<object>.Success(statistics));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取审计日志统计信息时发生错误");
                return StatusCode(500, ApiResponse.Failed("获取统计信息失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 导出审计日志
        /// </summary>
        /// <param name="request">导出请求</param>
        /// <returns>导出文件</returns>
        [HttpPost("export")]
        [RequirePermission(IdentityPermissions.AuditLogs.Export)]
        public async Task<IActionResult> ExportAuditLogs([FromBody] ExportAuditLogsRequest request)
        {
            try
            {
                var (logs, _) = await _auditLogService.GetAuditLogsAsync(
                    page: 1,
                    pageSize: request.MaxRecords > 0 ? request.MaxRecords : 10000,
                    userId: request.UserId,
                    action: request.Action,
                    module: request.Module,
                    result: request.Result,
                    startTime: request.StartTime,
                    endTime: request.EndTime);

                // 记录导出操作
                await _auditLogService.LogSuccessAsync(
                    action: AuditLogActions.DataExport,
                    description: $"导出 {logs.Count} 条审计日志",
                    module: "Identity",
                    user: User,
                    entityType: "AuditLog",
                    httpContext: HttpContext,
                    isSensitive: true,
                    properties: new { 
                        exportCount = logs.Count,
                        filters = new { request.UserId, request.Action, request.Module, request.Result, request.StartTime, request.EndTime }
                    });

                // 这里可以实现实际的导出逻辑，例如生成Excel或CSV文件
                // 为了简化示例，这里只返回一个模拟的文件内容
                var csvContent = "Id,UserName,Action,Description,Module,Result,CreatedAt\n";
                foreach (var log in logs)
                {
                    csvContent += $"{log.Id},{log.UserName},{log.Action},{log.Description},{log.Module},{log.Result},{log.CreatedAt:yyyy-MM-dd HH:mm:ss}\n";
                }

                var bytes = System.Text.Encoding.UTF8.GetBytes(csvContent);
                var fileResult = File(bytes, "text/csv", $"audit_logs_{DateTimeUtils.Now:yyyyMMdd_HHmmss}.csv");
                
                // 对于文件下载，我们需要特殊处理，因为ApiResponse包装会影响文件下载
                // 这里我们可以返回一个包含文件信息的ApiResponse
                return Ok(ApiResponse<object>.Success(new
                {
                    fileName = $"audit_logs_{DateTimeUtils.Now:yyyyMMdd_HHmmss}.csv",
                    contentType = "text/csv",
                    fileSize = bytes.Length,
                    downloadUrl = $"/api/auditlog/download/{DateTimeUtils.Now:yyyyMMdd_HHmmss}" // 假设有下载端点
                }, "审计日志导出成功"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "导出审计日志时发生错误");
                return StatusCode(500, ApiResponse.Failed("导出审计日志失败，请稍后再试"));
            }
        }
    }
}