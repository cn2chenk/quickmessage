using QuickMessage.Modules.Identity.Permissions;
using QuickMessage.Modules.Identity.Services;

namespace QuickMessage.Modules.Identity.Extensions
{
    /// <summary>
    /// 身份认证模块服务注册扩展
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// 注册身份认证模块的权限系统
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <returns>服务集合</returns>
        public static IServiceCollection AddIdentityPermissions(this IServiceCollection services)
        {
            // 注册身份认证模块的权限提供者
            services.AddSingleton<IPermissionProvider, IdentityPermissionProvider>();

            // 注册权限管理器（单例模式，确保权限定义在整个应用程序生命周期内保持一致）
            services.AddSingleton<IPermissionManager, PermissionManager>();

            return services;
        }

        /// <summary>
        /// 注册自定义权限提供者
        /// 其他模块可以调用此方法注册自己的权限
        /// </summary>
        /// <typeparam name="TPermissionProvider">权限提供者类型</typeparam>
        /// <param name="services">服务集合</param>
        /// <returns>服务集合</returns>
        /// <example>
        /// // 在消息模块中注册权限
        /// services.AddPermissionProvider&lt;MessagePermissionProvider&gt;();
        /// </example>
        public static IServiceCollection AddPermissionProvider<TPermissionProvider>(this IServiceCollection services)
            where TPermissionProvider : class, IPermissionProvider
        {
            services.AddSingleton<IPermissionProvider, TPermissionProvider>();
            return services;
        }
    }
}

/*
 * 使用示例：
 * 
 * 1. 在 Startup.cs 或 Program.cs 中注册身份认证模块权限：
 * 
 *    public void ConfigureServices(IServiceCollection services)
 *    {
 *        // 注册身份认证模块权限系统
 *        services.AddIdentityPermissions();
 *        
 *        // 其他模块注册自己的权限提供者
 *        services.AddPermissionProvider<MessagePermissionProvider>();
 *        services.AddPermissionProvider<FilePermissionProvider>();
 *    }
 * 
 * 2. 在控制器或服务中使用权限管理器：
 * 
 *    public class PermissionController : ControllerBase
 *    {
 *        private readonly IPermissionManager _permissionManager;
 *        
 *        public PermissionController(IPermissionManager permissionManager)
 *        {
 *            _permissionManager = permissionManager;
 *        }
 *        
 *        [HttpGet("api/permissions")]
 *        public IActionResult GetAllPermissions()
 *        {
 *            // 获取所有权限
 *            var permissions = _permissionManager.GetAllPermissionDescriptors();
 *            return Ok(permissions);
 *        }
 *        
 *        [HttpGet("api/permissions/groups/{group}")]
 *        public IActionResult GetPermissionsByGroup(string group)
 *        {
 *            // 按分组获取权限
 *            var permissions = _permissionManager.GetPermissionsByGroup(group);
 *            return Ok(permissions);
 *        }
 *    }
 * 
 * 3. 创建其他模块的权限提供者示例：
 * 
 *    public class MessagePermissionProvider : IPermissionProvider
 *    {
 *        public string Group => "Message";
 *        public string GroupDisplayName => "消息管理";
 *        public int Priority => 20;
 *        
 *        public IEnumerable<string> GetPermissions()
 *        {
 *            return GetPermissionDescriptors().Select(p => p.Name);
 *        }
 *        
 *        public IEnumerable<PermissionDescriptor> GetPermissionDescriptors()
 *        {
 *            return new List<PermissionDescriptor>
 *            {
 *                new PermissionDescriptor
 *                {
 *                    Name = "message.send",
 *                    DisplayName = "发送消息",
 *                    Description = "发送消息给其他用户",
 *                    Group = Group,
 *                    Order = 1
 *                },
 *                new PermissionDescriptor
 *                {
 *                    Name = "message.receive",
 *                    DisplayName = "接收消息",
 *                    Description = "接收其他用户发送的消息",
 *                    Group = Group,
 *                    Order = 2
 *                }
 *            };
 *        }
 *    }
 */