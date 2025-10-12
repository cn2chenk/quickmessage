using System.ComponentModel.DataAnnotations;

namespace QuickMessage.Modules.Identity.DTOs.User
{
    /// <summary>
    /// 重置密码请求模型
    /// </summary>
    public class ResetPasswordRequest
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [Required(ErrorMessage = "用户ID不能为空")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// 新密码
        /// </summary>
        [Required(ErrorMessage = "新密码不能为空")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "密码长度必须在6-100个字符之间")]
        public string NewPassword { get; set; } = string.Empty;

        /// <summary>
        /// 确认新密码
        /// </summary>
        [Required(ErrorMessage = "确认新密码不能为空")]
        [Compare("NewPassword", ErrorMessage = "两次输入的密码不一致")]
        public string ConfirmNewPassword { get; set; } = string.Empty;

        /// <summary>
        /// 重置原因
        /// </summary>
        [StringLength(200, ErrorMessage = "重置原因长度不能超过200个字符")]
        public string? Reason { get; set; }
    }
}