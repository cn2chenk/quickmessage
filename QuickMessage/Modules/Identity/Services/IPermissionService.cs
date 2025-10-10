using System.Security.Claims;

namespace QuickMessage.Modules.Identity.Services
{
    /// <summary>
    /// 权限验证服务接口
    /// 用于检查用户是否具有特定权限
    /// </summary>
    public interface IPermissionService
    {
        /// <summary>
        /// 检查用户是否拥有指定权限
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="permissionName">权限名称</param>
        /// <returns>是否拥有权限</returns>
        Task<bool> HasPermissionAsync(string userId, string permissionName);

        /// <summary>
        /// 检查用户是否拥有所有指定的权限
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="permissionNames">权限名称列表</param>
        /// <returns>是否拥有所有权限</returns>
        Task<bool> HasAllPermissionsAsync(string userId, params string[] permissionNames);

        /// <summary>
        /// 检查用户是否拥有任一指定权限
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="permissionNames">权限名称列表</param>
        /// <returns>是否拥有任一权限</returns>
        Task<bool> HasAnyPermissionAsync(string userId, params string[] permissionNames);

        /// <summary>
        /// 获取用户的所有权限（包含角色权限和额外权限）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>权限名称列表</returns>
        Task<List<string>> GetUserPermissionsAsync(string userId);

        /// <summary>
        /// 为角色分配权限
        /// </summary>
        /// <param name="roleId">角色ID</param>
        /// <param name="permissionNames">权限名称列表</param>
        Task AssignPermissionsToRoleAsync(string roleId, List<string> permissionNames);

        /// <summary>
        /// 获取角色的所有权限
        /// </summary>
        /// <param name="roleId">角色ID</param>
        /// <returns>权限名称列表</returns>
        Task<List<string>> GetRolePermissionsAsync(string roleId);

        /// <summary>
        /// 为用户添加额外权限（不通过角色）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="permissionNames">权限名称列表</param>
        Task AddUserExtraPermissionsAsync(string userId, List<string> permissionNames);

        /// <summary>
        /// 移除用户的额外权限
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="permissionNames">权限名称列表</param>
        Task RemoveUserExtraPermissionsAsync(string userId, List<string> permissionNames);

        /// <summary>
        /// 检查当前登录用户是否拥有指定权限
        /// </summary>
        /// <param name="user">当前用户的ClaimsPrincipal</param>
        /// <param name="permissionName">权限名称</param>
        /// <returns>是否拥有权限</returns>
        Task<bool> HasPermissionAsync(ClaimsPrincipal user, string permissionName);
    }
}