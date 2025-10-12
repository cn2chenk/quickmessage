using System;
using System.Collections.Generic;

namespace QuickMessage.Modules.Identity.DTOs.Auth
{
    /// <summary>
    /// 令牌验证结果
    /// </summary>
    public class TokenValidationResult
    {
        /// <summary>
        /// 验证是否成功
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 用户权限列表
        /// </summary>
        public IEnumerable<string> Permissions { get; set; } = new List<string>();

        /// <summary>
        /// 错误信息
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// 令牌过期时间
        /// </summary>
        public DateTime? Expiration { get; set; }

        /// <summary>
        /// 令牌签发时间
        /// </summary>
        public DateTime? IssuedAt { get; set; }
    }
}