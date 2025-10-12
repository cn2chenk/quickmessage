using System.ComponentModel.DataAnnotations;

namespace QuickMessage.Modules.Identity.DTOs.Permission
{
    /// <summary>
    /// 检查权限请求模型
    /// </summary>
    public class CheckPermissionsRequest
    {
        /// <summary>
        /// 权限列表
        /// </summary>
        [Required(ErrorMessage = "权限列表不能为空")]
        public List<string> Permissions { get; set; } = new List<string>();

        /// <summary>
        /// 匹配模式：All-需要全部权限，Any-拥有任一权限即可
        /// </summary>
        public string MatchMode { get; set; } = "All";
    }
}