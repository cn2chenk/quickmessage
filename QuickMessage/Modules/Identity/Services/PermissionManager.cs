using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.Permissions;

namespace QuickMessage.Modules.Identity.Services
{
    /// <summary>
    /// 权限管理器实现
    /// 通过依赖注入收集所有 IPermissionProvider，统一管理系统权限
    /// </summary>
    public class PermissionManager : IPermissionManager
    {
        private readonly IEnumerable<IPermissionProvider> _permissionProviders;
        private readonly ILogger<PermissionManager> _logger;

        // 权限缓存
        private List<PermissionDescriptor> _cachedPermissions = new List<PermissionDescriptor>();
        private Dictionary<string, PermissionDescriptor> _permissionDictionary = new Dictionary<string, PermissionDescriptor>();
        private Dictionary<string, string> _groupDictionary = new Dictionary<string, string>();
        private readonly object _lockObject = new object();

        /// <summary>
        /// 构造函数，注入所有权限提供者
        /// </summary>
        /// <param name="permissionProviders">所有注册的权限提供者</param>
        /// <param name="logger">日志记录器</param>
        public PermissionManager(IEnumerable<IPermissionProvider> permissionProviders, ILogger<PermissionManager> logger)
        {
            _permissionProviders = permissionProviders ?? throw new ArgumentNullException(nameof(permissionProviders));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            // 初始化时加载所有权限
            InitializePermissions();
        }

        /// <summary>
        /// 初始化权限缓存
        /// </summary>
        private void InitializePermissions()
        {
            lock (_lockObject)
            {
                try
                {
                    _logger.LogInformation("开始初始化权限系统...");

                    // 按优先级排序权限提供者
                    var sortedProviders = _permissionProviders
                        .OrderBy(p => p.Priority)
                        .ToList();

                    _logger.LogInformation($"发现 {sortedProviders.Count} 个权限提供者");

                    // 收集所有权限
                    _cachedPermissions = new List<PermissionDescriptor>();
                    _permissionDictionary = new Dictionary<string, PermissionDescriptor>();
                    _groupDictionary = new Dictionary<string, string>();

                    foreach (var provider in sortedProviders)
                    {
                        try
                        {
                            var permissions = provider.GetPermissionDescriptors()?.ToList();
                            if (permissions == null || !permissions.Any())
                            {
                                _logger.LogWarning($"权限提供者 {provider.Group} 未提供任何权限");
                                continue;
                            }

                            _logger.LogInformation($"从 {provider.Group} 加载 {permissions.Count} 个权限");

                            // 添加分组信息
                            if (!_groupDictionary.ContainsKey(provider.Group))
                            {
                                _groupDictionary[provider.Group] = provider.GroupDisplayName;
                            }

                            // 添加权限
                            foreach (var permission in permissions)
                            {
                                if (string.IsNullOrWhiteSpace(permission.Name))
                                {
                                    _logger.LogWarning($"发现空权限名称，来自提供者 {provider.Group}");
                                    continue;
                                }

                                // 检查重复权限
                                if (_permissionDictionary.ContainsKey(permission.Name))
                                {
                                    _logger.LogWarning($"发现重复权限: {permission.Name}，将被覆盖");
                                }

                                _cachedPermissions.Add(permission);
                                _permissionDictionary[permission.Name] = permission;
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"从权限提供者 {provider.Group} 加载权限时发生错误");
                        }
                    }

                    _logger.LogInformation($"权限系统初始化完成，共加载 {_cachedPermissions.Count} 个权限，{_groupDictionary.Count} 个分组");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "初始化权限系统时发生严重错误");
                    throw;
                }
            }
        }

        /// <summary>
        /// 获取系统中所有权限
        /// </summary>
        public IEnumerable<string> GetAllPermissions()
        {
            return _cachedPermissions.Select(p => p.Name);
        }

        /// <summary>
        /// 获取所有权限的详细描述
        /// </summary>
        public IEnumerable<PermissionDescriptor> GetAllPermissionDescriptors()
        {
            return _cachedPermissions.ToList();
        }

        /// <summary>
        /// 根据分组获取权限
        /// </summary>
        public IEnumerable<PermissionDescriptor> GetPermissionsByGroup(string group)
        {
            if (string.IsNullOrWhiteSpace(group))
            {
                throw new ArgumentException("分组名称不能为空", nameof(group));
            }

            return _cachedPermissions
                .Where(p => p.Group.Equals(group, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Order)
                .ToList();
        }

        /// <summary>
        /// 获取所有权限分组
        /// </summary>
        public Dictionary<string, string> GetAllGroups()
        {
            return new Dictionary<string, string>(_groupDictionary);
        }

        /// <summary>
        /// 检查权限是否存在
        /// </summary>
        public bool PermissionExists(string permissionName)
        {
            if (string.IsNullOrWhiteSpace(permissionName))
            {
                return false;
            }

            return _permissionDictionary.ContainsKey(permissionName);
        }

        /// <summary>
        /// 获取指定权限的详细信息
        /// </summary>
        public PermissionDescriptor? GetPermission(string permissionName)
        {
            if (string.IsNullOrWhiteSpace(permissionName))
            {
                return null;
            }

            return _permissionDictionary.TryGetValue(permissionName, out var permission)
                ? permission
                : null;
        }

        /// <summary>
        /// 刷新权限缓存
        /// </summary>
        public Task RefreshPermissionsAsync()
        {
            return Task.Run(() =>
            {
                _logger.LogInformation("开始刷新权限缓存...");
                InitializePermissions();
                _logger.LogInformation("权限缓存刷新完成");
            });
        }
    }
}