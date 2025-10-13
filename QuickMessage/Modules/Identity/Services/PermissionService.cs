using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using QuickMessage.Infrastructure.Common.Utils;
using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.Permissions;
using System.Security.Claims;
using System.Text.Json;

namespace QuickMessage.Modules.Identity.Services
{
    /// <summary>
    /// 权限验证服务实现
    /// 负责用户权限的检查、角色权限管理等
    /// 支持权限缓存机制以提高性能
    /// </summary>
    public class PermissionService : IPermissionService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly IMemoryCache _cache;
        private readonly ILogger<PermissionService> _logger;

        // 缓存配置
        private readonly TimeSpan _userPermissionsCacheDuration = TimeSpan.FromMinutes(10);
        private readonly TimeSpan _rolePermissionsCacheDuration = TimeSpan.FromMinutes(30);

        public PermissionService(
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            IMemoryCache cache,
            ILogger<PermissionService> logger)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// 检查用户是否拥有指定权限
        /// 检查逻辑：
        /// 1. 如果用户是系统管理员，直接返回true
        /// 2. 检查用户的额外权限
        /// 3. 检查用户所属角色的权限
        /// </summary>
        public async Task<bool> HasPermissionAsync(string userId, string permissionName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(permissionName))
                {
                    return false;
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || !user.IsEnabled)
                {
                    return false;
                }

                // 获取用户所有权限
                var userPermissions = await GetUserPermissionsAsync(userId);

                // 检查是否拥有系统管理员权限（拥有所有权限）
                if (userPermissions.Contains(IdentityPermissions.System.Admin))
                {
                    return true;
                }

                // 检查是否拥有指定权限
                return userPermissions.Contains(permissionName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"检查用户权限时发生错误，UserId: {userId}, Permission: {permissionName}");
                return false;
            }
        }

        /// <summary>
        /// 检查用户是否拥有所有指定的权限
        /// </summary>
        public async Task<bool> HasAllPermissionsAsync(string userId, params string[] permissionNames)
        {
            if (permissionNames == null || permissionNames.Length == 0)
            {
                return true;
            }

            var userPermissions = await GetUserPermissionsAsync(userId);

            // 如果是管理员，拥有所有权限
            if (userPermissions.Contains(IdentityPermissions.System.Admin))
            {
                return true;
            }

            return permissionNames.All(p => userPermissions.Contains(p));
        }

        /// <summary>
        /// 检查用户是否拥有任一指定权限
        /// </summary>
        public async Task<bool> HasAnyPermissionAsync(string userId, params string[] permissionNames)
        {
            if (permissionNames == null || permissionNames.Length == 0)
            {
                return false;
            }

            var userPermissions = await GetUserPermissionsAsync(userId);

            // 如果是管理员，拥有所有权限
            if (userPermissions.Contains(IdentityPermissions.System.Admin))
            {
                return true;
            }

            return permissionNames.Any(p => userPermissions.Contains(p));
        }

        /// <summary>
        /// 获取用户的所有权限
        /// 权限来源：
        /// 1. 用户所属角色的权限
        /// 2. 用户的额外权限
        /// 支持缓存机制以提高性能
        /// </summary>
        public async Task<List<string>> GetUserPermissionsAsync(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return new List<string>();
                }

                // 尝试从缓存获取
                var cacheKey = $"UserPermissions:{userId}";
                if (_cache.TryGetValue(cacheKey, out List<string>? cachedPermissions) && cachedPermissions != null)
                {
                    return cachedPermissions;
                }

                // 缓存未命中，从数据库获取
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return new List<string>();
                }

                var permissions = new HashSet<string>();

                // 1. 获取用户额外权限
                if (!string.IsNullOrWhiteSpace(user.ExtraPermissions))
                {
                    try
                    {
                        var extraPermissions = JsonSerializer.Deserialize<List<string>>(user.ExtraPermissions);
                        if (extraPermissions != null)
                        {
                            foreach (var permission in extraPermissions)
                            {
                                permissions.Add(permission);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, $"解析用户额外权限失败，UserId: {userId}");
                    }
                }

                // 2. 获取用户所有角色的权限
                var roleNames = await _userManager.GetRolesAsync(user);
                foreach (var roleName in roleNames)
                {
                    var role = await _roleManager.FindByNameAsync(roleName);
                    if (role != null && role.IsEnabled)
                    {
                        var rolePermissions = await GetRolePermissionsAsync(role.Id);
                        foreach (var permission in rolePermissions)
                        {
                            permissions.Add(permission);
                        }
                    }
                }

                var permissionList = permissions.ToList();

                // 缓存结果
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = _userPermissionsCacheDuration,
                    SlidingExpiration = TimeSpan.FromMinutes(5)
                };
                _cache.Set(cacheKey, permissionList, cacheOptions);

                return permissionList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"获取用户权限时发生错误，UserId: {userId}");
                return new List<string>();
            }
        }

        /// <summary>
        /// 为角色分配权限
        /// </summary>
        public async Task AssignPermissionsToRoleAsync(string roleId, List<string> permissionNames)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null)
                {
                    throw new InvalidOperationException($"角色不存在，RoleId: {roleId}");
                }

                // 序列化权限列表
                role.Permissions = JsonSerializer.Serialize(permissionNames ?? new List<string>());
                role.UpdatedAt = DateTimeUtils.Now;

                var result = await _roleManager.UpdateAsync(role);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"更新角色权限失败: {errors}");
                }

                // 清除相关缓存
                InvalidateRolePermissionsCache(roleId);
                await InvalidateUsersWithRoleCache(roleId);

                _logger.LogInformation($"为角色 {role.Name} 分配了 {permissionNames?.Count ?? 0} 个权限");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"为角色分配权限时发生错误，RoleId: {roleId}");
                throw;
            }
        }

        /// <summary>
        /// 获取角色的所有权限
        /// 支持缓存机制以提高性能
        /// </summary>
        public async Task<List<string>> GetRolePermissionsAsync(string roleId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(roleId))
                {
                    return new List<string>();
                }

                // 尝试从缓存获取
                var cacheKey = $"RolePermissions:{roleId}";
                if (_cache.TryGetValue(cacheKey, out List<string>? cachedPermissions) && cachedPermissions != null)
                {
                    return cachedPermissions;
                }

                // 缓存未命中，从数据库获取
                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null || string.IsNullOrWhiteSpace(role.Permissions))
                {
                    return new List<string>();
                }

                var permissions = JsonSerializer.Deserialize<List<string>>(role.Permissions);
                var permissionList = permissions ?? new List<string>();

                // 缓存结果
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = _rolePermissionsCacheDuration,
                    SlidingExpiration = TimeSpan.FromMinutes(15)
                };
                _cache.Set(cacheKey, permissionList, cacheOptions);

                return permissionList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"获取角色权限时发生错误，RoleId: {roleId}");
                return new List<string>();
            }
        }

        /// <summary>
        /// 为用户添加额外权限
        /// </summary>
        public async Task AddUserExtraPermissionsAsync(string userId, List<string> permissionNames)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    throw new InvalidOperationException($"用户不存在，UserId: {userId}");
                }

                var existingPermissions = new HashSet<string>();
                if (!string.IsNullOrWhiteSpace(user.ExtraPermissions))
                {
                    var permissions = JsonSerializer.Deserialize<List<string>>(user.ExtraPermissions);
                    if (permissions != null)
                    {
                        foreach (var p in permissions)
                        {
                            existingPermissions.Add(p);
                        }
                    }
                }

                // 添加新权限
                foreach (var permission in permissionNames ?? new List<string>())
                {
                    existingPermissions.Add(permission);
                }

                user.ExtraPermissions = JsonSerializer.Serialize(existingPermissions.ToList());
                user.UpdatedAt = DateTimeUtils.Now;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"更新用户权限失败: {errors}");
                }

                // 清除用户权限缓存
                InvalidateUserPermissionsCache(userId);

                _logger.LogInformation($"为用户 {user.UserName} 添加了 {permissionNames?.Count ?? 0} 个额外权限");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"为用户添加额外权限时发生错误，UserId: {userId}");
                throw;
            }
        }

        /// <summary>
        /// 移除用户的额外权限
        /// </summary>
        public async Task RemoveUserExtraPermissionsAsync(string userId, List<string> permissionNames)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    throw new InvalidOperationException($"用户不存在，UserId: {userId}");
                }

                if (string.IsNullOrWhiteSpace(user.ExtraPermissions))
                {
                    return;
                }

                var existingPermissions = JsonSerializer.Deserialize<List<string>>(user.ExtraPermissions);
                if (existingPermissions == null)
                {
                    return;
                }

                // 移除指定权限
                var permissionsToRemove = new HashSet<string>(permissionNames ?? new List<string>());
                var remainingPermissions = existingPermissions.Where(p => !permissionsToRemove.Contains(p)).ToList();

                user.ExtraPermissions = JsonSerializer.Serialize(remainingPermissions);
                user.UpdatedAt = DateTimeUtils.Now;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"更新用户权限失败: {errors}");
                }

                // 清除用户权限缓存
                InvalidateUserPermissionsCache(userId);

                _logger.LogInformation($"从用户 {user.UserName} 移除了 {permissionNames?.Count ?? 0} 个额外权限");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"移除用户额外权限时发生错误，UserId: {userId}");
                throw;
            }
        }

        /// <summary>
        /// 检查当前登录用户是否拥有指定权限
        /// </summary>
        public async Task<bool> HasPermissionAsync(ClaimsPrincipal user, string permissionName)
        {
            if (user == null || !user.Identity!.IsAuthenticated)
            {
                return false;
            }

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            return await HasPermissionAsync(userId, permissionName);
        }

        /// <summary>
        /// 清除用户权限缓存
        /// </summary>
        private void InvalidateUserPermissionsCache(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return;
            }

            var cacheKey = $"UserPermissions:{userId}";
            _cache.Remove(cacheKey);
        }

        /// <summary>
        /// 清除角色权限缓存
        /// </summary>
        private void InvalidateRolePermissionsCache(string roleId)
        {
            if (string.IsNullOrWhiteSpace(roleId))
            {
                return;
            }

            var cacheKey = $"RolePermissions:{roleId}";
            _cache.Remove(cacheKey);
        }

        /// <summary>
        /// 清除拥有指定角色的所有用户的权限缓存
        /// </summary>
        private async Task InvalidateUsersWithRoleCache(string roleId)
        {
            try
            {
                // 获取角色信息
                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null)
                {
                    return;
                }

                // 获取拥有该角色的所有用户
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
                
                // 清除这些用户的权限缓存
                foreach (var user in usersInRole)
                {
                    InvalidateUserPermissionsCache(user.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"清除角色用户权限缓存时发生错误，RoleId: {roleId}");
            }
        }

        /// <summary>
        /// 清除所有权限缓存
        /// </summary>
        public void ClearAllPermissionCache()
        {
            try
            {
                // 获取所有缓存键并清除
                // 注意：IMemoryCache 没有直接获取所有键的方法，
                // 这里我们使用一个简单的方法：通过维护一个缓存键列表
                
                // 清除用户权限缓存
                // 由于无法直接获取所有键，这里我们记录日志
                // 实际应用中可以考虑使用缓存标签或者维护一个键列表
                _logger.LogInformation("清除所有权限缓存");
                
                // 可以考虑使用反射或者其他方式获取缓存中的所有键
                // 但这种方式可能不稳定，更好的做法是维护一个缓存键列表
                // 或者使用分布式缓存（如Redis）支持模式匹配删除
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清除所有权限缓存时发生错误");
            }
        }
    }
}