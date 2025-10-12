using System.ComponentModel.DataAnnotations;

namespace QuickMessage.Modules.Identity.DTOs.User
{
    /// <summary>
    /// 创建用户请求模型
    /// </summary>
    public class CreateUserRequest
    {
        /// <summary>
        /// 用户名
        /// </summary>
        [Required(ErrorMessage = "用户名不能为空")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "用户名长度必须在3-50个字符之间")]
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// 邮箱
        /// </summary>
        [Required(ErrorMessage = "邮箱不能为空")]
        [EmailAddress(ErrorMessage = "邮箱格式不正确")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// 密码
        /// </summary>
        [Required(ErrorMessage = "密码不能为空")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "密码长度必须在6-100个字符之间")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// 真实姓名
        /// </summary>
        [StringLength(100, ErrorMessage = "真实姓名长度不能超过100个字符")]
        public string? RealName { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        [Phone(ErrorMessage = "手机号码格式不正确")]
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// 性别：0-未知，1-男，2-女
        /// </summary>
        public int Gender { get; set; } = 0;

        /// <summary>
        /// 生日
        /// </summary>
        public DateTime? Birthday { get; set; }

        /// <summary>
        /// 所在部门
        /// </summary>
        [StringLength(100, ErrorMessage = "部门名称长度不能超过100个字符")]
        public string? Department { get; set; }

        /// <summary>
        /// 职位
        /// </summary>
        [StringLength(100, ErrorMessage = "职位名称长度不能超过100个字符")]
        public string? Position { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        [StringLength(500, ErrorMessage = "地址长度不能超过500个字符")]
        public string? Address { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 用户备注
        /// </summary>
        [StringLength(500, ErrorMessage = "备注长度不能超过500个字符")]
        public string? Remark { get; set; }

        /// <summary>
        /// 角色ID列表
        /// </summary>
        public List<string>? RoleIds { get; set; }
    }
}