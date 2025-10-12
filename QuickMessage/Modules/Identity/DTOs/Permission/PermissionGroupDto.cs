namespace QuickMessage.Modules.Identity.DTOs.Permission
{
    /// <summary>
    /// 权限分组DTO
    /// </summary>
    public class PermissionGroupDto
    {
        /// <summary>
        /// 分组名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 分组显示名称
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// 权限列表
        /// </summary>
        public List<PermissionDto> Permissions { get; set; } = new List<PermissionDto>();
    }
}