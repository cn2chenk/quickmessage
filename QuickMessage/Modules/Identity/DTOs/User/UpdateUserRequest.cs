using System.ComponentModel.DataAnnotations;

namespace QuickMessage.Modules.Identity.DTOs.User
{
    /// <summary>
    /// 更新用户请求模型
    /// </summary>
    public class UpdateUserRequest
    {
        /// <summary>
        /// 邮箱
        /// </summary>
        [EmailAddress(ErrorMessage = "邮箱格式不正确")]
        public string? Email { get; set; }

        /// <summary>
        /// 真实姓名
        /// </summary>
        [StringLength(100, ErrorMessage = "真实姓名长度不能超过100个字符")]
        public string? RealName { get; set; }

        /// <summary>
        /// 头像URL
        /// </summary>
        [StringLength(500, ErrorMessage = "头像URL长度不能超过500个字符")]
        public string? Avatar { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        [Phone(ErrorMessage = "手机号码格式不正确")]
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// 性别：0-未知，1-男，2-女
        /// </summary>
        public int? Gender { get; set; }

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
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// 是否已验证邮箱
        /// </summary>
        public bool? IsEmailVerified { get; set; }

        /// <summary>
        /// 是否已验证手机
        /// </summary>
        public bool? IsPhoneVerified { get; set; }

        /// <summary>
        /// 用户备注
        /// </summary>
        [StringLength(500, ErrorMessage = "备注长度不能超过500个字符")]
        public string? Remark { get; set; }

        /// <summary>
        /// 用户偏好设置（JSON格式）
        /// </summary>
        public string? Preferences { get; set; }

        /// <summary>
        /// 角色ID列表
        /// </summary>
        public List<string>? RoleIds { get; set; }
    }
}