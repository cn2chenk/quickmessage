namespace QuickMessage.Modules.Identity.DTOs.AuditLog
{
    /// <summary>
    /// 审计日志详情DTO
    /// </summary>
    public class AuditLogDetailDto : AuditLogDto
    {
        /// <summary>
        /// 操作前的数据（JSON格式）
        /// </summary>
        public string? OldValues { get; set; }

        /// <summary>
        /// 操作后的数据（JSON格式）
        /// </summary>
        public string? NewValues { get; set; }

        /// <summary>
        /// 用户代理
        /// </summary>
        public string? UserAgent { get; set; }

        /// <summary>
        /// 请求路径
        /// </summary>
        public string? RequestPath { get; set; }

        /// <summary>
        /// 请求方法
        /// </summary>
        public string? RequestMethod { get; set; }

        /// <summary>
        /// 额外属性（JSON格式）
        /// </summary>
        public string? Properties { get; set; }
    }
}