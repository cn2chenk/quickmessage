using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace QuickMessage.Modules.Identity.Attributes
{
    /// <summary>
    /// 权限验证特性
    /// 用于在控制器或方法上标记所需权限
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

            // 根据匹配模式检查权限
            if (MatchMode == PermissionMatchMode.All)
            {
                hasPermission = await permissionService.HasAllPermissionsAsync(userId, Permissions);
            }
            else
            {
                hasPermission = await permissionService.HasAnyPermissionAsync(userId, Permissions);
            }

            if (!hasPermission)
            {
                context.Result = new ForbidResult();
            }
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