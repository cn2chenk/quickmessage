using System.ComponentModel.DataAnnotations;

namespace QuickMessage.Modules.Identity.DTOs.AuditLog
{
    /// <summary>
    /// 批量删除审计日志请求模型
    /// </summary>
    public class BatchDeleteAuditLogsRequest
    {
        /// <summary>
        /// 日志ID列表
        /// </summary>
        [Required(ErrorMessage = "日志ID列表不能为空")]
        public List<string> LogIds { get; set; } = new List<string>();
    }
}