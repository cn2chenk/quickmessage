using System.ComponentModel.DataAnnotations;

namespace QuickMessage.Modules.Identity.DTOs.Auth
{
    /// <summary>
    /// 登录请求模型
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// 用户名或邮箱
        /// </summary>
        [Required(ErrorMessage = "用户名或邮箱不能为空")]
        public string UserNameOrEmail { get; set; } = string.Empty;

        /// <summary>
        /// 密码
        /// </summary>
        [Required(ErrorMessage = "密码不能为空")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// 是否记住登录状态
        /// </summary>
        public bool RememberMe { get; set; } = false;

        /// <summary>
        /// 验证码（可选）
        /// </summary>
        public string? CaptchaCode { get; set; }

        /// <summary>
        /// 验证码键值（可选）
        /// </summary>
        public string? CaptchaKey { get; set; }
    }
}