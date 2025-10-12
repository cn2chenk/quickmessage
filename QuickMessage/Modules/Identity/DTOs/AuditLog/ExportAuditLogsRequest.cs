using System.ComponentModel.DataAnnotations;

namespace QuickMessage.Modules.Identity.DTOs.AuditLog
{
    /// <summary>
    /// 导出审计日志请求模型
    /// </summary>
    public class ExportAuditLogsRequest
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public string? Action { get; set; }

        /// <summary>
        /// 操作模块
        /// </summary>
        public string? Module { get; set; }

        /// <summary>
        /// 操作结果
        /// </summary>
        public string? Result { get; set; }

        /// <summary>
        /// 是否只包含敏感操作
        /// </summary>
        public bool? IsSensitive { get; set; }

        /// <summary>
        /// 是否只包含系统操作
        /// </summary>
        public bool? IsSystemOperation { get; set; }

        /// <summary>
        /// 导出格式：Excel, Csv, Json
        /// </summary>
        public string Format { get; set; } = "Excel";

        /// <summary>
        /// 是否包含详细信息
        /// </summary>
        public bool IncludeDetails { get; set; } = false;

        /// <summary>
        /// 最大导出记录数（0表示不限制）
        /// </summary>
        [Range(0, 100000, ErrorMessage = "最大导出记录数不能超过100000")]
        public int MaxRecords { get; set; } = 10000;
    }
}