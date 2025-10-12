using System.ComponentModel.DataAnnotations;

namespace QuickMessage.Modules.Identity.DTOs.AuditLog
{
    /// <summary>
    /// 清理审计日志请求模型
    /// </summary>
    public class CleanupAuditLogsRequest
    {
        /// <summary>
        /// 保留天数（删除指定天数之前的日志）
        /// </summary>
        [Required(ErrorMessage = "保留天数不能为空")]
        [Range(1, 365, ErrorMessage = "保留天数必须在1-365之间")]
        public int RetentionDays { get; set; }

        /// <summary>
        /// 是否只清理成功的日志
        /// </summary>
        public bool OnlySuccessLogs { get; set; } = false;

        /// <summary>
        /// 是否只清理非敏感操作的日志
        /// </summary>
        public bool OnlyNonSensitiveLogs { get; set; } = false;

        /// <summary>
        /// 指定模块（为空则清理所有模块）
        /// </summary>
        public string? Module { get; set; }
    }
}