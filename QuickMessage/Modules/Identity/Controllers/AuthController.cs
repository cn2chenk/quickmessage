using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QuickMessage.Infrastructure.Common.Models;
using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.Services;
using QuickMessage.Modules.Identity.DTOs.Auth;
using System.Security.Claims;

namespace QuickMessage.Modules.Identity.Controllers
{
    /// <summary>
    /// 认证控制器
    /// 提供用户登录、注册、令牌管理等认证相关API
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly UserManager<User> _userManager;
        private readonly IPermissionService _permissionService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthService authService,
            UserManager<User> userManager,
            IPermissionService permissionService,
            ILogger<AuthController> logger)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _permissionService = permissionService ?? throw new ArgumentNullException(nameof(permissionService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request">登录请求</param>
        /// <returns>登录结果</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var result = await _authService.LoginAsync(request);
                
                if (result.Success)
                {
                    return Ok(ApiResponse<LoginResult>.Success(result, "登录成功"));
                }
                
                return BadRequest(ApiResponse<LoginResult>.Failed(result.ErrorMessage ?? "登录失败"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户登录时发生错误");
                return StatusCode(500, ApiResponse.Failed("登录失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="request">注册请求</param>
        /// <returns>注册结果</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var result = await _authService.RegisterAsync(request);
                
                if (result.Success)
                {
                    return Ok(ApiResponse<RegisterResult>.Success(result, "注册成功"));
                }
                
                // 如果是注册功能被关闭，返回403 Forbidden状态码
                if (result.ErrorCode == "REGISTRATION_DISABLED")
                {
                    return StatusCode(403, ApiResponse<RegisterResult>.Failed(result.ErrorMessage ?? "注册功能已关闭"));
                }
                
                return BadRequest(ApiResponse<RegisterResult>.Failed(result.ErrorMessage ?? "注册失败", result.ValidationErrors));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户注册时发生错误");
                return StatusCode(500, ApiResponse.Failed("注册失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 刷新访问令牌
        /// </summary>
        /// <param name="request">刷新令牌请求</param>
        /// <returns>新的令牌对</returns>
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.RefreshToken))
                {
                    return BadRequest(ApiResponse.Failed("刷新令牌不能为空"));
                }

                var result = await _authService.RefreshTokenAsync(request.RefreshToken);
                
                if (result.Success)
                {
                    return Ok(ApiResponse<TokenRefreshResult>.Success(result, "令牌刷新成功"));
                }
                
                return BadRequest(ApiResponse<TokenRefreshResult>.Failed(result.ErrorMessage ?? "令牌刷新失败"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刷新令牌时发生错误");
                return StatusCode(500, ApiResponse.Failed("刷新令牌失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 用户登出
        /// </summary>
        /// <returns>登出结果</returns>
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return BadRequest(ApiResponse.Failed("无效的用户信息"));
                }

                var result = await _authService.LogoutAsync(userId);
                
                if (result.Success)
                {
                    return Ok(ApiResponse<LogoutResult>.Success(result, "登出成功"));
                }
                
                return BadRequest(ApiResponse<LogoutResult>.Failed(result.ErrorMessage ?? "登出失败"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户登出时发生错误");
                return StatusCode(500, ApiResponse.Failed("登出失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="request">修改密码请求</param>
        /// <returns>修改结果</returns>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponse.Failed("输入参数无效"));
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return BadRequest(ApiResponse.Failed("无效的用户信息"));
                }

                var result = await _authService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);
                
                if (result.Success)
                {
                    return Ok(ApiResponse<ChangePasswordResult>.Success(result, "密码修改成功"));
                }
                
                return BadRequest(ApiResponse<ChangePasswordResult>.Failed(result.ErrorMessage ?? "密码修改失败", result.ValidationErrors));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "修改密码时发生错误");
                return StatusCode(500, ApiResponse.Failed("修改密码失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 检查用户名是否已存在
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <returns>检查结果</returns>
        [HttpGet("check-username")]
        public async Task<IActionResult> CheckUserNameExists([FromQuery] string userName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userName))
                {
                    return BadRequest(ApiResponse.Failed("用户名不能为空"));
                }

                var exists = await _authService.UserNameExistsAsync(userName);
                return Ok(ApiResponse<object>.Success(new { exists }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查用户名是否存在时发生错误");
                return StatusCode(500, ApiResponse.Failed("检查失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 检查邮箱是否已存在
        /// </summary>
        /// <param name="email">邮箱</param>
        /// <returns>检查结果</returns>
        [HttpGet("check-email")]
        public async Task<IActionResult> CheckEmailExists([FromQuery] string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return BadRequest(ApiResponse.Failed("邮箱不能为空"));
                }

                var exists = await _authService.EmailExistsAsync(email);
                return Ok(ApiResponse<object>.Success(new { exists }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查邮箱是否存在时发生错误");
                return StatusCode(500, ApiResponse.Failed("检查失败，请稍后再试"));
            }
        }

        /// <summary>
        /// 获取当前用户信息
        /// </summary>
        /// <returns>用户信息</returns>
        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return BadRequest(ApiResponse.Failed("无效的用户信息"));
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(ApiResponse.Failed("用户不存在"));
                }

                var roles = await _userManager.GetRolesAsync(user);
                var permissions = await _permissionService.GetUserPermissionsAsync(user.Id);

                var userInfo = new DTOs.Auth.UserInfo
                {
                    Id = user.Id,
                    UserName = user.UserName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    RealName = user.RealName,
                    Avatar = user.Avatar,
                    IsEnabled = user.IsEnabled,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt,
                    Permissions = permissions,
                    Roles = roles.ToList()
                };
                
                return Ok(ApiResponse<DTOs.Auth.UserInfo>.Success(userInfo));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户信息时发生错误");
                return StatusCode(500, ApiResponse.Failed("获取用户信息失败，请稍后再试"));
            }
        }
    }
}
