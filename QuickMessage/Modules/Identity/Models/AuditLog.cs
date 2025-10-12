namespace QuickMessage.Modules.Identity.Models
{
    /// <summary>
    /// 审计日志实体类
    /// 记录系统中的重要操作和事件
    /// </summary>
    public class AuditLog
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
        /// 操作类型：Login, Logout, CreateUser, UpdateUser, DeleteUser, CreateRole, UpdateRole, DeleteRole, AssignPermission等
        /// </summary>
        public string Action { get; set; } = string.Empty;

        /// <summary>
        /// 操作描述
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 操作模块：Identity, Message, File等
        /// </summary>
        public string Module { get; set; } = string.Empty;

        /// <summary>
        /// 操作的实体类型：User, Role, Permission等
        /// </summary>
        public string? EntityType { get; set; }

        /// <summary>
        /// 操作的实体ID
        /// </summary>
        public string? EntityId { get; set; }

        /// <summary>
        /// 操作前的数据（JSON格式）
        /// </summary>
        public string? OldValues { get; set; }

        /// <summary>
        /// 操作后的数据（JSON格式）
        /// </summary>
        public string? NewValues { get; set; }

        /// <summary>
        /// 操作结果：Success, Failed, Warning
        /// </summary>
        public string Result { get; set; } = string.Empty;

        /// <summary>
        /// 错误信息（如果有）
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// 操作IP地址
        /// </summary>
        public string? IpAddress { get; set; }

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
        /// 操作耗时（毫秒）
        /// </summary>
        public long? Duration { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// 额外属性（JSON格式）
        /// </summary>
        public string? Properties { get; set; }

        /// <summary>
        /// 是否为敏感操作
        /// </summary>
        public bool IsSensitive { get; set; } = false;

        /// <summary>
        /// 是否为系统操作
        /// </summary>
        public bool IsSystemOperation { get; set; } = false;
    }
}