using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuickMessage.Modules.Identity.Attributes;
using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.Permissions;
using QuickMessage.Modules.Identity.Services;
using QuickMessage.Modules.Identity.DTOs.User;
using System.Security.Claims;

namespace QuickMessage.Modules.Identity.Controllers
{
    /// <summary>
    /// 用户管理控制器
    /// 提供用户管理相关API
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly IPermissionService _permissionService;
        private readonly ILogger<UserController> _logger;

        public UserController(
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            IPermissionService permissionService,
            ILogger<UserController> logger)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
            _permissionService = permissionService ?? throw new ArgumentNullException(nameof(permissionService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="page">页码</param>
        /// <param name="pageSize">每页大小</param>
        /// <param name="search">搜索关键词</param>
        /// <returns>用户列表</returns>
        [HttpGet]
        [RequirePermission(IdentityPermissions.Users.View)]
        public async Task<IActionResult> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null)
        {
            try
            {
                var query = _userManager.Users.AsQueryable();

                // 搜索过滤
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(u => 
                        u.UserName!.Contains(search) || 
                        u.Email!.Contains(search) || 
                        u.RealName.Contains(search));
                }

                var totalCount = await query.CountAsync();
                var users = await query
                    .OrderBy(u => u.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new UserListItem
                    {
                        Id = u.Id,
                        UserName = u.UserName!,
                        Email = u.Email!,
                        RealName = u.RealName,
                        Avatar = u.Avatar,
                        IsEnabled = u.IsEnabled,
                        CreatedAt = u.CreatedAt,
                        LastLoginAt = u.LastLoginAt
                    })
                    .ToListAsync();

                return Ok(new
                {
                    success = true,
                    data = users,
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
                _logger.LogError(ex, "获取用户列表时发生错误");
                return StatusCode(500, new { success = false, message = "获取用户列表失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 获取用户详细信息
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns>用户详细信息</returns>
        [HttpGet("{id}")]
        [RequirePermission(IdentityPermissions.Users.View)]
        public async Task<IActionResult> GetUser(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    return NotFound(new { success = false, message = "用户不存在" });
                }

                var roles = await _userManager.GetRolesAsync(user);
                var permissions = await _permissionService.GetUserPermissionsAsync(user.Id);

                var userDetail = new UserDetail
                {
                    Id = user.Id,
                    UserName = user.UserName!,
                    Email = user.Email!,
                    RealName = user.RealName,
                    Avatar = user.Avatar,
                    IsEnabled = user.IsEnabled,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt,
                    LastLoginAt = user.LastLoginAt,
                    Remark = user.Remark,
                    Roles = roles.ToList(),
                    Permissions = permissions
                };

                return Ok(new { success = true, data = userDetail });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"获取用户详细信息时发生错误，UserId: {id}");
                return StatusCode(500, new { success = false, message = "获取用户信息失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 创建用户
        /// </summary>
        /// <param name="request">创建用户请求</param>
        /// <returns>创建结果</returns>
        [HttpPost]
        [RequirePermission(IdentityPermissions.Users.Create)]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "输入参数无效" });
                }

                // 检查用户名是否已存在
                var existingUser = await _userManager.FindByNameAsync(request.UserName);
                if (existingUser != null)
                {
                    return BadRequest(new { success = false, message = "用户名已存在" });
                }

                // 检查邮箱是否已存在
                existingUser = await _userManager.FindByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { success = false, message = "邮箱已存在" });
                }

                // 创建用户
                var user = new User
                {
                    UserName = request.UserName,
                    Email = request.Email,
                    RealName = request.RealName ?? string.Empty,
                    PhoneNumber = request.PhoneNumber,
                    Gender = request.Gender,
                    Birthday = request.Birthday,
                    Department = request.Department,
                    Position = request.Position,
                    Address = request.Address,
                    Remark = request.Remark ?? string.Empty,
                    IsEnabled = request.IsEnabled
                };

                var result = await _userManager.CreateAsync(user, request.Password);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return BadRequest(new { success = false, message = "创建用户失败", errors });
                }

                // 分配角色
                if (request.RoleIds != null && request.RoleIds.Any())
                {
                    var roleNames = new List<string>();
                    foreach (var roleId in request.RoleIds)
                    {
                        var role = await _roleManager.FindByIdAsync(roleId);
                        if (role != null)
                        {
                            roleNames.Add(role.Name!);
                        }
                    }
                    
                    if (roleNames.Any())
                    {
                        await _userManager.AddToRolesAsync(user, roleNames);
                    }
                }

                _logger.LogInformation($"用户 {user.UserName} 创建成功");

                return Ok(new { success = true, message = "用户创建成功", userId = user.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "创建用户时发生错误");
                return StatusCode(500, new { success = false, message = "创建用户失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="request">更新用户请求</param>
        /// <returns>更新结果</returns>
        [HttpPut("{id}")]
        [RequirePermission(IdentityPermissions.Users.Edit)]
        public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "输入参数无效" });
                }

                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    return NotFound(new { success = false, message = "用户不存在" });
                }

                // 更新用户信息
                if (!string.IsNullOrEmpty(request.Email))
                    user.Email = request.Email;
                if (request.RealName != null)
                    user.RealName = request.RealName;
                if (request.Avatar != null)
                    user.Avatar = request.Avatar;
                if (request.PhoneNumber != null)
                    user.PhoneNumber = request.PhoneNumber;
                if (request.Gender.HasValue)
                    user.Gender = request.Gender.Value;
                if (request.Birthday.HasValue)
                    user.Birthday = request.Birthday.Value;
                if (request.Department != null)
                    user.Department = request.Department;
                if (request.Position != null)
                    user.Position = request.Position;
                if (request.Address != null)
                    user.Address = request.Address;
                if (request.Remark != null)
                    user.Remark = request.Remark;
                if (request.IsEnabled.HasValue)
                    user.IsEnabled = request.IsEnabled.Value;
                if (request.IsEmailVerified.HasValue)
                    user.IsEmailVerified = request.IsEmailVerified.Value;
                if (request.IsPhoneVerified.HasValue)
                    user.IsPhoneVerified = request.IsPhoneVerified.Value;
                if (request.Preferences != null)
                    user.Preferences = request.Preferences;
                if (request.RoleIds != null)
                {
                    // 获取当前用户角色
                    var currentRoles = await _userManager.GetRolesAsync(user);
                    
                    // 获取新的角色名称
                    var newRoleNames = new List<string>();
                    foreach (var roleId in request.RoleIds)
                    {
                        var role = await _roleManager.FindByIdAsync(roleId);
                        if (role != null)
                        {
                            newRoleNames.Add(role.Name!);
                        }
                    }
                    
                    // 移除不再拥有的角色
                    var rolesToRemove = currentRoles.Except(newRoleNames).ToList();
                    if (rolesToRemove.Any())
                    {
                        await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
                    }
                    
                    // 添加新角色
                    var rolesToAdd = newRoleNames.Except(currentRoles).ToList();
                    if (rolesToAdd.Any())
                    {
                        await _userManager.AddToRolesAsync(user, rolesToAdd);
                    }
                }
                user.UpdatedAt = DateTime.UtcNow;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return BadRequest(new { success = false, message = "更新用户失败", errors });
                }

                _logger.LogInformation($"用户 {user.UserName} 信息更新成功");

                return Ok(new { success = true, message = "用户信息更新成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"更新用户信息时发生错误，UserId: {id}");
                return StatusCode(500, new { success = false, message = "更新用户信息失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns>删除结果</returns>
        [HttpDelete("{id}")]
        [RequirePermission(IdentityPermissions.Users.Delete)]
        public async Task<IActionResult> DeleteUser(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    return NotFound(new { success = false, message = "用户不存在" });
                }

                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return BadRequest(new { success = false, message = "删除用户失败", errors });
                }

                _logger.LogInformation($"用户 {user.UserName} 删除成功");

                return Ok(new { success = true, message = "用户删除成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"删除用户时发生错误，UserId: {id}");
                return StatusCode(500, new { success = false, message = "删除用户失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 重置用户密码
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="request">重置密码请求</param>
        /// <returns>重置结果</returns>
        [HttpPost("{id}/reset-password")]
        [RequirePermission(IdentityPermissions.Users.ResetPassword)]
        public async Task<IActionResult> ResetPassword(string id, [FromBody] ResetPasswordRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "输入参数无效" });
                }

                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    return NotFound(new { success = false, message = "用户不存在" });
                }

                // 生成重置令牌
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                
                // 执行密码重置
                var result = await _userManager.ResetPasswordAsync(user, resetToken, request.NewPassword);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return BadRequest(new { success = false, message = "重置密码失败", errors });
                }

                _logger.LogInformation($"用户 {user.UserName} 密码重置成功");

                return Ok(new { success = true, message = "密码重置成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"重置用户密码时发生错误，UserId: {id}");
                return StatusCode(500, new { success = false, message = "重置密码失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 启用/禁用用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="request">启用/禁用请求</param>
        /// <returns>操作结果</returns>
        [HttpPost("{id}/toggle-status")]
        [RequirePermission(IdentityPermissions.Users.Disable)]
        public async Task<IActionResult> ToggleUserStatus(string id, [FromBody] ToggleUserStatusRequest request)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    return NotFound(new { success = false, message = "用户不存在" });
                }

                user.IsEnabled = request.IsEnabled;
                user.UpdatedAt = DateTime.UtcNow;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return BadRequest(new { success = false, message = "操作失败", errors });
                }

                var action = request.IsEnabled ? "启用" : "禁用";
                _logger.LogInformation($"用户 {user.UserName} {action}成功");

                return Ok(new { success = true, message = $"用户{action}成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"启用/禁用用户时发生错误，UserId: {id}");
                return StatusCode(500, new { success = false, message = "操作失败，请稍后再试" });
            }
        }

        /// <summary>
        /// 获取当前用户信息
        /// </summary>
        /// <returns>当前用户信息</returns>
        [HttpGet("current")]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return BadRequest(new { success = false, message = "无效的用户信息" });
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new { success = false, message = "用户不存在" });
                }

                var roles = await _userManager.GetRolesAsync(user);
                var permissions = await _permissionService.GetUserPermissionsAsync(user.Id);

                var userDetail = new UserDetail
                {
                    Id = user.Id,
                    UserName = user.UserName!,
                    Email = user.Email!,
                    RealName = user.RealName,
                    Avatar = user.Avatar,
                    IsEnabled = user.IsEnabled,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt,
                    LastLoginAt = user.LastLoginAt,
                    Remark = user.Remark,
                    Roles = roles.ToList(),
                    Permissions = permissions
                };

                return Ok(new { success = true, data = userDetail });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取当前用户信息时发生错误");
                return StatusCode(500, new { success = false, message = "获取用户信息失败，请稍后再试" });
            }
        }
    }

}