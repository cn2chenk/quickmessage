namespace QuickMessage.Modules.Identity.DTOs.AuditLog
{
    /// <summary>
    /// 审计日志DTO
    /// </summary>
    public class AuditLogDto
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// 操作用户ID
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// 操作用户名
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public string Action { get; set; } = string.Empty;

        /// <summary>
        /// 操作描述
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 操作模块
        /// </summary>
        public string Module { get; set; } = string.Empty;

        /// <summary>
        /// 操作的实体类型
        /// </summary>
        public string? EntityType { get; set; }

        /// <summary>
        /// 操作的实体ID
        /// </summary>
        public string? EntityId { get; set; }

        /// <summary>
        /// 操作结果
        /// </summary>
        public string Result { get; set; } = string.Empty;

        /// <summary>
        /// 错误信息
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// 操作IP地址
        /// </summary>
        public string? IpAddress { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 是否为敏感操作
        /// </summary>
        public bool IsSensitive { get; set; } = false;

        /// <summary>
        /// 是否为系统操作
        /// </summary>
        public bool IsSystemOperation { get; set; } = false;

        /// <summary>
        /// 操作耗时（毫秒）
        /// </summary>
        public long? Duration { get; set; }
    }
}