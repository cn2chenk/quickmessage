using System.ComponentModel.DataAnnotations;

namespace QuickMessage.Modules.Identity.DTOs.Role
{
    /// <summary>
    /// 分配权限请求模型
    /// </summary>
    public class AssignPermissionsRequest
    {
        /// <summary>
        /// 权限列表
        /// </summary>
        [Required(ErrorMessage = "权限列表不能为空")]
        public List<string> Permissions { get; set; } = new List<string>();
    }
}