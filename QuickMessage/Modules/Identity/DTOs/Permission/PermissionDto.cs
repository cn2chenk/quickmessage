namespace QuickMessage.Modules.Identity.DTOs.Permission
{
    /// <summary>
    /// 权限DTO
    /// </summary>
    public class PermissionDto
    {
        /// <summary>
        /// 权限名称
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 权限显示名称
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// 权限描述
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// 是否可分配
        /// </summary>
        public bool IsAssignable { get; set; } = true;

        /// <summary>
        /// 是否为内置权限
        /// </summary>
        public bool IsBuiltIn { get; set; } = false;

        /// <summary>
        /// 父权限名称
        /// </summary>
        public string ParentName { get; set; } = string.Empty;

        /// <summary>
        /// 权限分组
        /// </summary>
        public string Group { get; set; } = string.Empty;

        /// <summary>
        /// 权限排序
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// 用户是否拥有此权限
        /// </summary>
        public bool HasPermission { get; set; } = false;
    }
}