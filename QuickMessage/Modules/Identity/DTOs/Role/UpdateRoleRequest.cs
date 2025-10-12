using System.ComponentModel.DataAnnotations;

namespace QuickMessage.Modules.Identity.DTOs.Role
{
    /// <summary>
    /// 更新角色请求模型
    /// </summary>
    public class UpdateRoleRequest
    {
        /// <summary>
        /// 角色显示名称（中文名称）
        /// </summary>
        [StringLength(100, ErrorMessage = "角色显示名称长度不能超过100个字符")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 角色描述
        /// </summary>
        [StringLength(500, ErrorMessage = "角色描述长度不能超过500个字符")]
        public string? Description { get; set; }

        /// <summary>
        /// 角色类型：0-普通角色，1-管理角色，2-系统角色
        /// </summary>
        public int? RoleType { get; set; }

        /// <summary>
        /// 角色级别（数值越大级别越高）
        /// </summary>
        public int? Level { get; set; }

        /// <summary>
        /// 角色排序
        /// </summary>
        public int? Sort { get; set; }

        /// <summary>
        /// 角色图标
        /// </summary>
        [StringLength(100, ErrorMessage = "角色图标长度不能超过100个字符")]
        public string? Icon { get; set; }

        /// <summary>
        /// 角色颜色
        /// </summary>
        [StringLength(20, ErrorMessage = "角色颜色长度不能超过20个字符")]
        public string? Color { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// 是否为默认角色（新用户注册时自动分配）
        /// </summary>
        public bool? IsDefault { get; set; }

        /// <summary>
        /// 最大用户数量（0表示无限制）
        /// </summary>
        public int? MaxUserCount { get; set; }

        /// <summary>
        /// 角色拥有的权限列表
        /// </summary>
        public List<string>? Permissions { get; set; }

        /// <summary>
        /// 角色扩展属性（JSON格式）
        /// </summary>
        public string? ExtendedProperties { get; set; }
    }
}