using System.ComponentModel.DataAnnotations;

namespace QuickMessage.Modules.Identity.DTOs.User
{
    /// <summary>
    /// 切换用户状态请求模型
    /// </summary>
    public class ToggleUserStatusRequest
    {
        /// <summary>
        /// 是否启用
        /// </summary>
        [Required(ErrorMessage = "状态不能为空")]
        public bool IsEnabled { get; set; }

        /// <summary>
        /// 状态变更原因
        /// </summary>
        [StringLength(200, ErrorMessage = "原因长度不能超过200个字符")]
        public string? Reason { get; set; }
    }
}