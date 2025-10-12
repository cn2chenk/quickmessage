using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuickMessage.Modules.Identity.Attributes;
using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.Permissions;
using QuickMessage.Modules.Identity.Services;
using QuickMessage.Modules.Identity.DTOs.Role;
using System.Text.Json;

namespace QuickMessage.Modules.Identity.Controllers
{
    /// <summary>
    /// 角色管理控制器
    /// 提供角色管理相关API
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RoleController : ControllerBase
    {
        private readonly RoleManager<Role> _roleManager;
        private readonly UserManager<User> _userManager;
        private readonly IPermissionService _permissionService;
        private readonly IPermissionManager _permissionManager;
        private readonly ILogger<RoleController> _logger;

        public RoleController(
            RoleManager<Role> roleManager,
            UserManager<User> userManager,
            IPermissionService permissionService,
            IPermissionManager permissionManager,
            ILogger<RoleController> logger)
        {
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _permissionService = permissionService ?? throw new ArgumentNullException(nameof(permissionService));
            _permissionManager = permissionManager ?? throw new ArgumentNullException(nameof(permissionManager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// 获取角色列表
        /// </summary>
        /// <param name="page">页码</param>
        /// <param name="pageSize">每页大小</param>
        /// <param name="search">搜索关键词</param>
        /// <returns>角色列表</returns>
        [HttpGet]
        [RequirePermission(IdentityPermissions.Roles.View)]
        public async Task<IActionResult> GetRoles([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null)
        {
            try
            {
                var query = _roleManager.Roles.AsQueryable();

                // 搜索过滤
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(r => 
                        r.Name!.Contains(search) || 
                        r.DisplayName.Contains(search) || 
                        r.Description.Contains(search));
                }

                var totalCount = await query.CountAsync();
                var roles = await query
                    .OrderBy(r => r.Name)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(r => new RoleListItem
                    {
                        Id = r.Id,
                        Name = r.Name!,
                        DisplayName = r.DisplayName,
                        Description = r.Description,
                        IsBuiltIn = r.IsBuiltIn,
                        IsEnabled = r.IsEnabled,
                        CreatedAt = r.CreatedAt,
                        UpdatedAt = r.UpdatedAt,
                        UserCount = 0 // 将在下面计算
                    })
                    .ToListAsync();

                // 计算每个角色的用户数量
                foreach (var role in roles)
                {
                    var roleEntity = await _roleManager.FindByNameAsync(role.Name);
                    if (roleEntity != null)
                    {
                        role.UserCount = (await _userManager.GetUsersInRoleAsync(role.Name)).Count;
                    }
                }

                return Ok(new
                {
                    success = true,
                    data = roles,
                    pagination = new
                    {
                        page,
                        pageSize,
                        totalCount,
                        totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取角色列表时发生错误");
                return StatusCode(500, new { success = false, message = "获取角色列表失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 获取角色详细信息
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <returns>角色详细信息</returns>
        [HttpGet("{id}")]
        [RequirePermission(IdentityPermissions.Roles.View)]
        public async Task<IActionResult> GetRole(string id)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                {
                    return NotFound(new { success = false, message = "角色不存在" });
                }

                // 获取角色权限
                var permissions = await _permissionService.GetRolePermissionsAsync(role.Id);
                
                // 获取角色用户
                var users = await _userManager.GetUsersInRoleAsync(role.Name!);
                var userList = users.Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.Email,
                    u.RealName,
                    u.IsEnabled
                }).ToList();

                var roleDetail = new RoleDetail
                {
                    Id = role.Id,
                    Name = role.Name!,
                    DisplayName = role.DisplayName,
                    Description = role.Description,
                    IsBuiltIn = role.IsBuiltIn,
                    IsEnabled = role.IsEnabled,
                    CreatedAt = role.CreatedAt,
                    UpdatedAt = role.UpdatedAt,
                    Permissions = permissions,
                    Users = userList.Cast<object>().ToList()
                };

                return Ok(new { success = true, data = roleDetail });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"获取角色详细信息时发生错误，RoleId: {id}");
                return StatusCode(500, new { success = false, message = "获取角色信息失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 创建角色
        /// </summary>
        /// <param name="request">创建角色请求</param>
        /// <returns>创建结果</returns>
        [HttpPost]
        [RequirePermission(IdentityPermissions.Roles.Create)]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "输入参数无效" });
                }

                // 检查角色名是否已存在
                var existingRole = await _roleManager.FindByNameAsync(request.Name);
                if (existingRole != null)
                {
                    return BadRequest(new { success = false, message = "角色名已存在" });
                }

                // 创建角色
                var role = new Role(request.Name)
                {
                    DisplayName = request.DisplayName ?? string.Empty,
                    Description = request.Description ?? string.Empty,
                    RoleType = request.RoleType,
                    Level = request.Level,
                    Sort = request.Sort,
                    Icon = request.Icon,
                    Color = request.Color,
                    IsBuiltIn = request.IsBuiltIn,
                    IsEnabled = request.IsEnabled,
                    IsDefault = request.IsDefault,
                    MaxUserCount = request.MaxUserCount
                };

                var result = await _roleManager.CreateAsync(role);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return BadRequest(new { success = false, message = "创建角色失败", errors });
                }

                // 分配权限
                if (request.Permissions != null && request.Permissions.Any())
                {
                    await _permissionService.AssignPermissionsToRoleAsync(role.Id, request.Permissions.ToList());
                }

                _logger.LogInformation($"角色 {role.Name} 创建成功");

                return Ok(new { success = true, message = "角色创建成功", roleId = role.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "创建角色时发生错误");
                return StatusCode(500, new { success = false, message = "创建角色失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 更新角色信息
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <param name="request">更新角色请求</param>
        /// <returns>更新结果</returns>
        [HttpPut("{id}")]
        [RequirePermission(IdentityPermissions.Roles.Edit)]
        public async Task<IActionResult> UpdateRole(string id, [FromBody] UpdateRoleRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "输入参数无效" });
                }

                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                {
                    return NotFound(new { success = false, message = "角色不存在" });
                }

                // 更新角色信息
                if (!string.IsNullOrEmpty(request.DisplayName))
                    role.DisplayName = request.DisplayName;
                if (request.Description != null)
                    role.Description = request.Description;
                if (request.RoleType.HasValue)
                    role.RoleType = request.RoleType.Value;
                if (request.Level.HasValue)
                    role.Level = request.Level.Value;
                if (request.Sort.HasValue)
                    role.Sort = request.Sort.Value;
                if (request.Icon != null)
                    role.Icon = request.Icon;
                if (request.Color != null)
                    role.Color = request.Color;
                if (request.IsEnabled.HasValue)
                    role.IsEnabled = request.IsEnabled.Value;
                if (request.IsDefault.HasValue)
                    role.IsDefault = request.IsDefault.Value;
                if (request.MaxUserCount.HasValue)
                    role.MaxUserCount = request.MaxUserCount.Value;
                if (request.ExtendedProperties != null)
                    role.ExtendedProperties = request.ExtendedProperties;
                if (request.Permissions != null)
                {
                    await _permissionService.AssignPermissionsToRoleAsync(role.Id, request.Permissions);
                }
                role.UpdatedAt = DateTime.UtcNow;

                var result = await _roleManager.UpdateAsync(role);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return BadRequest(new { success = false, message = "更新角色失败", errors });
                }

                _logger.LogInformation($"角色 {role.Name} 信息更新成功");

                return Ok(new { success = true, message = "角色信息更新成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"更新角色信息时发生错误，RoleId: {id}");
                return StatusCode(500, new { success = false, message = "更新角色信息失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <returns>删除结果</returns>
        [HttpDelete("{id}")]
        [RequirePermission(IdentityPermissions.Roles.Delete)]
        public async Task<IActionResult> DeleteRole(string id)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                {
                    return NotFound(new { success = false, message = "角色不存在" });
                }

                // 内置角色不允许删除
                if (role.IsBuiltIn)
                {
                    return BadRequest(new { success = false, message = "内置角色不允许删除" });
                }

                // 检查是否有用户使用该角色
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
                if (usersInRole.Any())
                {
                    return BadRequest(new { success = false, message = "该角色下还有用户，无法删除" });
                }

                var result = await _roleManager.DeleteAsync(role);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return BadRequest(new { success = false, message = "删除角色失败", errors });
                }

                _logger.LogInformation($"角色 {role.Name} 删除成功");

                return Ok(new { success = true, message = "角色删除成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"删除角色时发生错误，RoleId: {id}");
                return StatusCode(500, new { success = false, message = "删除角色失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 为角色分配权限
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <param name="request">分配权限请求</param>
        /// <returns>分配结果</returns>
        [HttpPost("{id}/assign-permissions")]
        [RequirePermission(IdentityPermissions.Roles.AssignPermissions)]
        public async Task<IActionResult> AssignPermissionsToRole(string id, [FromBody] AssignPermissionsRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "输入参数无效" });
                }

                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                {
                    return NotFound(new { success = false, message = "角色不存在" });
                }

                // 验证权限是否存在
                var allPermissions = _permissionManager.GetAllPermissions().ToList();
                var invalidPermissions = request.Permissions.Where(p => !allPermissions.Contains(p)).ToList();
                if (invalidPermissions.Any())
                {
                    return BadRequest(new { success = false, message = "包含无效的权限", invalidPermissions });
                }

                await _permissionService.AssignPermissionsToRoleAsync(role.Id, request.Permissions.ToList());

                _logger.LogInformation($"为角色 {role.Name} 分配了 {request.Permissions.Count} 个权限");

                return Ok(new { success = true, message = "权限分配成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"为角色分配权限时发生错误，RoleId: {id}");
                return StatusCode(500, new { success = false, message = "权限分配失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 获取所有可用权限
        /// </summary>
        /// <returns>权限列表</returns>
        [HttpGet("permissions")]
        [RequirePermission(IdentityPermissions.Permissions.View)]
        public IActionResult GetAllPermissions()
        {
            try
            {
                var permissions = _permissionManager.GetAllPermissionDescriptors()
                    .GroupBy(p => p.Group)
                    .Select(g => new
                    {
                        group = g.Key,
                        groupName = _permissionManager.GetAllGroups().GetValueOrDefault(g.Key, g.Key),
                        permissions = g.OrderBy(p => p.Order).Select(p => new
                        {
                            p.Name,
                            p.DisplayName,
                            p.Description,
                            p.IsAssignable
                        })
                    })
                    .OrderBy(g => g.group);

                return Ok(new { success = true, data = permissions });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取权限列表时发生错误");
                return StatusCode(500, new { success = false, message = "获取权限列表失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 获取角色的权限
        /// </summary>
        /// <param name="id">角色ID</param>
        /// <returns>角色权限列表</returns>
        [HttpGet("{id}/permissions")]
        [RequirePermission(IdentityPermissions.Roles.View)]
        public async Task<IActionResult> GetRolePermissions(string id)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                {
                    return NotFound(new { success = false, message = "角色不存在" });
                }

                var permissions = await _permissionService.GetRolePermissionsAsync(role.Id);

                return Ok(new { success = true, data = permissions });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"获取角色权限时发生错误，RoleId: {id}");
                return StatusCode(500, new { success = false, message = "获取角色权限失败，请稍后再试" });
            }
        }
    }

}