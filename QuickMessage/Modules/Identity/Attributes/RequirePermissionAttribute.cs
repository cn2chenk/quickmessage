using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace QuickMessage.Modules.Identity.Attributes
{
    /// <summary>
    /// 权限验证特性
    /// 用于在控制器或方法上标记所需权限
    /// 支持缓存机制以提高性能
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequirePermissionAttribute : Attribute, IAsyncAuthorizationFilter
    {
        /// <summary>
        /// 所需权限列表
        /// </summary>
        public string[] Permissions { get; }

        /// <summary>
        /// 权限验证模式
        /// All: 需要拥有所有权限
        /// Any: 需要拥有任一权限
        /// </summary>
        public PermissionMatchMode MatchMode { get; set; } = PermissionMatchMode.All;

        /// <summary>
        /// 是否启用缓存（默认启用）
        /// </summary>
        public bool EnableCache { get; set; } = true;

        /// <summary>
        /// 缓存过期时间（分钟，默认5分钟）
        /// </summary>
        public int CacheExpirationMinutes { get; set; } = 5;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permissions">所需权限列表</param>
        public RequirePermissionAttribute(params string[] permissions)
        {
            Permissions = permissions ?? throw new ArgumentNullException(nameof(permissions));
        }

        /// <summary>
        /// 执行权限验证
        /// </summary>
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            // 检查是否允许匿名访问
            var allowAnonymous = context.ActionDescriptor.EndpointMetadata
                .Any(m => m is AllowAnonymousAttribute);

            if (allowAnonymous)
            {
                return;
            }

            var user = context.HttpContext.User;

            // 检查用户是否已认证
            if (user == null || !user.Identity!.IsAuthenticated)
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            // 如果没有指定权限，只要已认证就通过
            if (Permissions == null || Permissions.Length == 0)
            {
                return;
            }

            // 获取用户ID
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            // 获取权限服务
            var permissionService = context.HttpContext.RequestServices
                .GetRequiredService<Services.IPermissionService>();

            bool hasPermission = false;

            // 如果启用缓存，尝试从缓存获取权限验证结果
            if (EnableCache)
            {
                var cache = context.HttpContext.RequestServices.GetService<IMemoryCache>();
                if (cache != null)
                {
                    var cacheKey = GenerateCacheKey(userId, Permissions, MatchMode);
                    
                    if (cache.TryGetValue(cacheKey, out bool cachedResult))
                    {
                        hasPermission = cachedResult;
                    }
                    else
                    {
                        // 执行权限检查
                        hasPermission = await PerformPermissionCheck(permissionService, userId);
                        
                        // 缓存结果
                        var cacheOptions = new MemoryCacheEntryOptions
                        {
                            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheExpirationMinutes),
                            SlidingExpiration = TimeSpan.FromMinutes(CacheExpirationMinutes / 2)
                        };
                        cache.Set(cacheKey, hasPermission, cacheOptions);
                    }
                }
                else
                {
                    // 缓存服务不可用，直接执行权限检查
                    hasPermission = await PerformPermissionCheck(permissionService, userId);
                }
            }
            else
            {
                // 未启用缓存，直接执行权限检查
                hasPermission = await PerformPermissionCheck(permissionService, userId);
            }

            if (!hasPermission)
            {
                context.Result = new ForbidResult();
            }
        }

        /// <summary>
        /// 执行权限检查
        /// </summary>
        private async Task<bool> PerformPermissionCheck(Services.IPermissionService permissionService, string userId)
        {
            if (MatchMode == PermissionMatchMode.All)
            {
                return await permissionService.HasAllPermissionsAsync(userId, Permissions);
            }
            else
            {
                return await permissionService.HasAnyPermissionAsync(userId, Permissions);
            }
        }

        /// <summary>
        /// 生成缓存键
        /// </summary>
        private string GenerateCacheKey(string userId, string[] permissions, PermissionMatchMode matchMode)
        {
            var permissionsKey = string.Join(",", permissions.OrderBy(p => p));
            return $"PermissionCheck:{userId}:{matchMode}:{permissionsKey}";
        }
    }

    /// <summary>
    /// 权限匹配模式
    /// </summary>
    public enum PermissionMatchMode
    {
        /// <summary>
        /// 需要拥有所有指定权限
        /// </summary>
        All,

        /// <summary>
        /// 需要拥有任一指定权限
        /// </summary>
        Any
    }
}