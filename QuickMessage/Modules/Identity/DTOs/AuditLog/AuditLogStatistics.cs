using System;
using System.Collections.Generic;

namespace QuickMessage.Modules.Identity.DTOs.AuditLog
{
    /// <summary>
    /// 审计日志统计信息
    /// </summary>
    public class AuditLogStatistics
    {
        /// <summary>
        /// 总日志数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 成功操作数
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 失败操作数
        /// </summary>
        public int FailureCount { get; set; }

        /// <summary>
        /// 警告操作数
        /// </summary>
        public int WarningCount { get; set; }

        /// <summary>
        /// 敏感操作数
        /// </summary>
        public int SensitiveCount { get; set; }

        /// <summary>
        /// 系统操作数
        /// </summary>
        public int SystemOperationCount { get; set; }

        /// <summary>
        /// 按模块统计
        /// </summary>
        public Dictionary<string, int> ModuleStatistics { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// 按操作类型统计
        /// </summary>
        public Dictionary<string, int> ActionStatistics { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// 按用户统计（前10名）
        /// </summary>
        public Dictionary<string, int> UserStatistics { get; set; } = new Dictionary<string, int>();

        /// <summary>
        /// 按日期统计（最近30天）
        /// </summary>
        public Dictionary<DateTime, int> DailyStatistics { get; set; } = new Dictionary<DateTime, int>();
    }
}