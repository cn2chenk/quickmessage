using QuickMessage.Modules.Identity.Models;

namespace QuickMessage.Modules.Identity.Services
{
    /// <summary>
    /// 权限管理器接口
    /// 负责收集所有模块的权限定义，提供统一的权限查询和管理功能
    /// </summary>
    public interface IPermissionManager
    {
        /// <summary>
        /// 获取系统中所有注册的权限
        /// </summary>
        /// <returns>所有权限字符串列表</returns>
        IEnumerable<string> GetAllPermissions();

        /// <summary>
        /// 获取所有权限的详细描述信息
        /// </summary>
        /// <returns>权限描述信息列表</returns>
        IEnumerable<PermissionDescriptor> GetAllPermissionDescriptors();

        /// <summary>
        /// 根据分组获取权限
        /// </summary>
        /// <param name="group">分组名称</param>
        /// <returns>该分组下的权限描述信息列表</returns>
        IEnumerable<PermissionDescriptor> GetPermissionsByGroup(string group);

        /// <summary>
        /// 获取所有权限分组
        /// </summary>
        /// <returns>分组名称和显示名称的字典</returns>
        Dictionary<string, string> GetAllGroups();

        /// <summary>
        /// 检查权限是否存在
        /// </summary>
        /// <param name="permissionName">权限名称</param>
        /// <returns>权限是否存在</returns>
        bool PermissionExists(string permissionName);

        /// <summary>
        /// 获取指定权限的详细信息
        /// </summary>
        /// <param name="permissionName">权限名称</param>
        /// <returns>权限描述信息，不存在则返回 null</returns>
        PermissionDescriptor? GetPermission(string permissionName);

        /// <summary>
        /// 刷新权限缓存
        /// 重新从所有权限提供者加载权限定义
        /// </summary>
        Task RefreshPermissionsAsync();
    }
}