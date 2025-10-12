using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickMessage.Modules.Identity.Attributes;
using QuickMessage.Modules.Identity.DTOs.Permission;
using QuickMessage.Modules.Identity.Permissions;
using QuickMessage.Modules.Identity.Services;
using System.Security.Claims;

namespace QuickMessage.Modules.Identity.Controllers
{
    /// <summary>
    /// 权限管理控制器
    /// 提供权限管理相关API
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PermissionController : ControllerBase
    {
        private readonly IPermissionManager _permissionManager;
        private readonly IPermissionService _permissionService;
        private readonly ILogger<PermissionController> _logger;

        public PermissionController(
            IPermissionManager permissionManager,
            IPermissionService permissionService,
            ILogger<PermissionController> logger)
        {
            _permissionManager = permissionManager ?? throw new ArgumentNullException(nameof(permissionManager));
            _permissionService = permissionService ?? throw new ArgumentNullException(nameof(permissionService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// 获取所有权限
        /// </summary>
        /// <returns>权限列表</returns>
        [HttpGet]
        [RequirePermission(IdentityPermissions.Permissions.View)]
        public IActionResult GetAllPermissions()
        {
            try
            {
                var permissions = _permissionManager.GetAllPermissionDescriptors()
                    .GroupBy(p => p.Group)
                    .Select(g => new PermissionGroupDto
                    {
                        Name = g.Key,
                        DisplayName = _permissionManager.GetAllGroups().GetValueOrDefault(g.Key, g.Key),
                        Permissions = g.OrderBy(p => p.Order).Select(p => new PermissionDto
                        {
                            Name = p.Name,
                            DisplayName = p.DisplayName,
                            Description = p.Description,
                            IsAssignable = p.IsAssignable,
                            IsBuiltIn = p.IsBuiltIn,
                            ParentName = p.ParentName,
                            Order = p.Order
                        }).ToList()
                    })
                    .OrderBy(g => g.Name)
                    .ToList();

                return Ok(new { success = true, data = permissions });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取权限列表时发生错误");
                return StatusCode(500, new { success = false, message = "获取权限列表失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 根据分组获取权限
        /// </summary>
        /// <param name="group">分组名称</param>
        /// <returns>权限列表</returns>
        [HttpGet("group/{group}")]
        [RequirePermission(IdentityPermissions.Permissions.View)]
        public IActionResult GetPermissionsByGroup(string group)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(group))
                {
                    return BadRequest(new { success = false, message = "分组名称不能为空" });
                }

                var permissions = _permissionManager.GetPermissionsByGroup(group)
                    .OrderBy(p => p.Order)
                    .Select(p => new PermissionDto
                    {
                        Name = p.Name,
                        DisplayName = p.DisplayName,
                        Description = p.Description,
                        IsAssignable = p.IsAssignable,
                        IsBuiltIn = p.IsBuiltIn,
                        ParentName = p.ParentName,
                        Order = p.Order
                    })
                    .ToList();

                return Ok(new { success = true, data = permissions });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"根据分组获取权限时发生错误，Group: {group}");
                return StatusCode(500, new { success = false, message = "获取权限失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 获取所有权限分组
        /// </summary>
        /// <returns>权限分组列表</returns>
        [HttpGet("groups")]
        [RequirePermission(IdentityPermissions.Permissions.View)]
        public IActionResult GetAllGroups()
        {
            try
            {
                var groups = _permissionManager.GetAllGroups()
                    .Select(g => new PermissionGroupDto
                    {
                        Name = g.Key,
                        DisplayName = g.Value
                    })
                    .OrderBy(g => g.Name)
                    .ToList();

                return Ok(new { success = true, data = groups });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取权限分组时发生错误");
                return StatusCode(500, new { success = false, message = "获取权限分组失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 获取当前用户的权限
        /// </summary>
        /// <returns>用户权限列表</returns>
        [HttpGet("my-permissions")]
        public async Task<IActionResult> GetMyPermissions()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return BadRequest(new { success = false, message = "无效的用户信息" });
                }

                var permissions = await _permissionService.GetUserPermissionsAsync(userId);

                // 获取权限详细信息
                var permissionDetails = new List<object>();
                foreach (var permission in permissions)
                {
                    var descriptor = _permissionManager.GetPermission(permission);
                    if (descriptor != null)
                    {
                        permissionDetails.Add(new
                        {
                            descriptor.Name,
                            descriptor.DisplayName,
                            descriptor.Description,
                            descriptor.Group,
                            descriptor.Order
                        });
                    }
                }

                // 按分组组织权限
                var groupedPermissions = permissionDetails
                    .GroupBy(p => new { Group = (string?)p.GetType().GetProperty("Group")?.GetValue(p) ?? "" })
                    .Select(g => new
                    {
                        Group = g.Key.Group,
                        GroupName = _permissionManager.GetAllGroups().GetValueOrDefault(g.Key.Group, g.Key.Group),
                        Permissions = g.OrderBy(p => (int)(p.GetType().GetProperty("Order")?.GetValue(p) ?? 0))
                    })
                    .OrderBy(g => g.Group)
                    .ToList();

                return Ok(new { success = true, data = groupedPermissions });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取当前用户权限时发生错误");
                return StatusCode(500, new { success = false, message = "获取用户权限失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 检查当前用户是否拥有指定权限
        /// </summary>
        /// <param name="permissions">权限名称列表</param>
        /// <returns>检查结果</returns>
        [HttpPost("check")]
        public async Task<IActionResult> CheckPermissions([FromBody] CheckPermissionsRequest request)
        {
            try
            {
                if (request.Permissions == null || !request.Permissions.Any())
                {
                    return BadRequest(new { success = false, message = "权限列表不能为空" });
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return BadRequest(new { success = false, message = "无效的用户信息" });
                }

                bool hasPermission;
                if (request.MatchMode == "All")
                {
                    hasPermission = await _permissionService.HasAllPermissionsAsync(userId, request.Permissions.ToArray());
                }
                else
                {
                    hasPermission = await _permissionService.HasAnyPermissionAsync(userId, request.Permissions.ToArray());
                }

                return Ok(new { success = true, hasPermission });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查用户权限时发生错误");
                return StatusCode(500, new { success = false, message = "检查权限失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 刷新权限缓存
        /// </summary>
        /// <returns>刷新结果</returns>
        [HttpPost("refresh-cache")]
        [RequirePermission(IdentityPermissions.System.Admin)]
        public async Task<IActionResult> RefreshPermissionCache()
        {
            try
            {
                await _permissionManager.RefreshPermissionsAsync();
                
                // 清除权限服务缓存
                if (_permissionService is Services.PermissionService permissionService)
                {
                    permissionService.ClearAllPermissionCache();
                }

                _logger.LogInformation("权限缓存刷新成功");

                return Ok(new { success = true, message = "权限缓存刷新成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刷新权限缓存时发生错误");
                return StatusCode(500, new { success = false, message = "刷新权限缓存失败，请稍后再试" });
            }
        }
    }
}