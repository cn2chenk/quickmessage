using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using QuickMessage.Infrastructure.Common.Utils;
using QuickMessage.Modules.Identity.Configuration;
using QuickMessage.Modules.Identity.DTOs.Auth;
using QuickMessage.Modules.Identity.Models;
using System.Text.RegularExpressions;

namespace QuickMessage.Modules.Identity.Services
{
    /// <summary>
    /// 认证服务实现
    /// 提供用户登录、注册、令牌管理等认证相关功能
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly IPermissionService _permissionService;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthService> _logger;
        private readonly IdentitySettings _identitySettings;

        public AuthService(
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            IPermissionService permissionService,
            IJwtService jwtService,
            ILogger<AuthService> logger,
            IOptions<IdentitySettings> identitySettings)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
            _permissionService = permissionService ?? throw new ArgumentNullException(nameof(permissionService));
            _jwtService = jwtService ?? throw new ArgumentNullException(nameof(jwtService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _identitySettings = identitySettings?.Value ?? throw new ArgumentNullException(nameof(identitySettings));
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        public async Task<LoginResult> LoginAsync(LoginRequest request)
        {
            try
            {
                // 验证输入参数
                var validationResult = ValidateLoginRequest(request);
                if (!validationResult.IsValid)
                {
                    return new LoginResult
                    {
                        Success = false,
                        ErrorMessage = validationResult.ErrorMessage,
                        ErrorCode = "INVALID_INPUT"
                    };
                }

                // 查找用户（支持用户名或邮箱登录）
                var user = await FindUserByNameOrEmailAsync(request.UserNameOrEmail);
                if (user == null)
                {
                    return new LoginResult
                    {
                        Success = false,
                        ErrorMessage = "用户名或密码错误",
                        ErrorCode = "INVALID_CREDENTIALS"
                    };
                }

                // 检查用户是否被禁用
                if (!user.IsEnabled)
                {
                    return new LoginResult
                    {
                        Success = false,
                        ErrorMessage = "用户账号已被禁用",
                        ErrorCode = "USER_DISABLED"
                    };
                }

                // 验证密码
                var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
                if (!passwordValid)
                {
                    // 记录失败尝试
                    await _userManager.AccessFailedAsync(user);
                    
                    return new LoginResult
                    {
                        Success = false,
                        ErrorMessage = "用户名或密码错误",
                        ErrorCode = "INVALID_CREDENTIALS"
                    };
                }

                // 检查是否被锁定
                if (await _userManager.IsLockedOutAsync(user))
                {
                    return new LoginResult
                    {
                        Success = false,
                        ErrorMessage = "用户账号已被锁定，请稍后再试",
                        ErrorCode = "USER_LOCKED_OUT"
                    };
                }

                // 重置失败计数
                await _userManager.ResetAccessFailedCountAsync(user);

                // 获取用户权限
                var permissions = await _permissionService.GetUserPermissionsAsync(user.Id);

                // 生成令牌
                var accessToken = await _jwtService.GenerateAccessTokenAsync(user, permissions);
                var refreshToken = await _jwtService.GenerateRefreshTokenAsync(user);

                // 更新最后登录时间
                user.LastLoginAt = DateTimeUtils.Now;
                await _userManager.UpdateAsync(user);

                // 构建用户信息
                var userInfo = await BuildUserInfoAsync(user);

                _logger.LogInformation($"用户 {user.UserName} 登录成功");

                return new LoginResult
                {
                    Success = true,
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresAt = DateTimeUtils.Now.AddHours(1), // 默认1小时过期
                    User = userInfo
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户登录时发生错误");
                return new LoginResult
                {
                    Success = false,
                    ErrorMessage = "登录失败，请稍后再试",
                    ErrorCode = "LOGIN_ERROR"
                };
            }
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        public async Task<RegisterResult> RegisterAsync(RegisterRequest request)
        {
            try
            {
                // 检查是否允许用户注册
                if (!_identitySettings.AllowUserRegistration)
                {
                    return new RegisterResult
                    {
                        Success = false,
                        ErrorMessage = "系统已关闭用户注册功能",
                        ErrorCode = "REGISTRATION_DISABLED"
                    };
                }

                // 验证输入参数
                var validationResult = ValidateRegisterRequest(request);
                if (!validationResult.IsValid)
                {
                    return new RegisterResult
                    {
                        Success = false,
                        ErrorMessage = validationResult.ErrorMessage,
                        ErrorCode = "INVALID_INPUT",
                        ValidationErrors = validationResult.ValidationErrors
                    };
                }

                // 检查用户名是否已存在
                if (await _userManager.FindByNameAsync(request.UserName) != null)
                {
                    return new RegisterResult
                    {
                        Success = false,
                        ErrorMessage = "用户名已存在",
                        ErrorCode = "USERNAME_EXISTS"
                    };
                }

                // 检查邮箱是否已存在
                if (await _userManager.FindByEmailAsync(request.Email) != null)
                {
                    return new RegisterResult
                    {
                        Success = false,
                        ErrorMessage = "邮箱已存在",
                        ErrorCode = "EMAIL_EXISTS"
                    };
                }

                // 创建用户
                var user = new User
                {
                    UserName = request.UserName,
                    Email = request.Email,
                    RealName = request.RealName ?? string.Empty,
                    IsEnabled = true
                };

                var result = await _userManager.CreateAsync(user, request.Password);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return new RegisterResult
                    {
                        Success = false,
                        ErrorMessage = "注册失败",
                        ErrorCode = "REGISTRATION_FAILED",
                        ValidationErrors = errors
                    };
                }

                _logger.LogInformation($"用户 {user.UserName} 注册成功");

                return new RegisterResult
                {
                    Success = true,
                    UserId = user.Id
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户注册时发生错误");
                return new RegisterResult
                {
                    Success = false,
                    ErrorMessage = "注册失败，请稍后再试",
                    ErrorCode = "REGISTRATION_ERROR"
                };
            }
        }

        /// <summary>
        /// 刷新访问令牌
        /// </summary>
        public async Task<TokenRefreshResult> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    return new TokenRefreshResult
                    {
                        Success = false,
                        ErrorMessage = "刷新令牌不能为空",
                        ErrorCode = "INVALID_REFRESH_TOKEN"
                    };
                }

                // 验证刷新令牌
                var validationResult = await _jwtService.ValidateRefreshTokenAsync(refreshToken);
                if (!validationResult.IsValid || string.IsNullOrWhiteSpace(validationResult.UserId))
                {
                    return new TokenRefreshResult
                    {
                        Success = false,
                        ErrorMessage = "无效的刷新令牌",
                        ErrorCode = "INVALID_REFRESH_TOKEN"
                    };
                }

                // 获取用户信息
                var user = await _userManager.FindByIdAsync(validationResult.UserId);
                if (user == null || !user.IsEnabled)
                {
                    return new TokenRefreshResult
                    {
                        Success = false,
                        ErrorMessage = "用户不存在或已被禁用",
                        ErrorCode = "USER_NOT_FOUND"
                    };
                }

                // 获取用户权限
                var permissions = await _permissionService.GetUserPermissionsAsync(user.Id);

                // 生成新的令牌对
                var newAccessToken = await _jwtService.GenerateAccessTokenAsync(user, permissions);
                var newRefreshToken = await _jwtService.GenerateRefreshTokenAsync(user);

                _logger.LogInformation($"用户 {user.UserName} 刷新令牌成功");

                return new TokenRefreshResult
                {
                    Success = true,
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    ExpiresAt = DateTimeUtils.Now.AddHours(1) // 默认1小时过期
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刷新令牌时发生错误");
                return new TokenRefreshResult
                {
                    Success = false,
                    ErrorMessage = "刷新令牌失败，请稍后再试",
                    ErrorCode = "REFRESH_TOKEN_ERROR"
                };
            }
        }

        /// <summary>
        /// 用户登出
        /// </summary>
        public async Task<LogoutResult> LogoutAsync(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return new LogoutResult
                    {
                        Success = false,
                        ErrorMessage = "用户ID不能为空",
                        ErrorCode = "INVALID_USER_ID"
                    };
                }

                // 撤销用户的所有令牌
                await _jwtService.RevokeUserTokensAsync(userId);

                _logger.LogInformation($"用户 {userId} 登出成功");

                return new LogoutResult
                {
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "用户登出时发生错误");
                return new LogoutResult
                {
                    Success = false,
                    ErrorMessage = "登出失败，请稍后再试",
                    ErrorCode = "LOGOUT_ERROR"
                };
            }
        }

        /// <summary>
        /// 验证用户凭据
        /// </summary>
        public async Task<CredentialValidationResult> ValidateCredentialsAsync(string userName, string password)
        {
            try
            {
                var user = await FindUserByNameOrEmailAsync(userName);
                if (user == null)
                {
                    return new CredentialValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "用户不存在"
                    };
                }

                if (!user.IsEnabled)
                {
                    return new CredentialValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "用户已被禁用"
                    };
                }

                var passwordValid = await _userManager.CheckPasswordAsync(user, password);
                if (!passwordValid)
                {
                    return new CredentialValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "密码错误"
                    };
                }

                var isLockedOut = await _userManager.IsLockedOutAsync(user);
                var requiresTwoFactor = await _userManager.GetTwoFactorEnabledAsync(user);

                return new CredentialValidationResult
                {
                    IsValid = true,
                    User = user,
                    RequiresTwoFactor = requiresTwoFactor,
                    IsLockedOut = isLockedOut
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "验证用户凭据时发生错误");
                return new CredentialValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "验证失败"
                };
            }
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        public async Task<ChangePasswordResult> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return new ChangePasswordResult
                    {
                        Success = false,
                        ErrorMessage = "用户不存在",
                        ErrorCode = "USER_NOT_FOUND"
                    };
                }

                var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description).ToList();
                    return new ChangePasswordResult
                    {
                        Success = false,
                        ErrorMessage = "修改密码失败",
                        ErrorCode = "CHANGE_PASSWORD_FAILED",
                        ValidationErrors = errors
                    };
                }

                _logger.LogInformation($"用户 {user.UserName} 修改密码成功");

                return new ChangePasswordResult
                {
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "修改密码时发生错误");
                return new ChangePasswordResult
                {
                    Success = false,
                    ErrorMessage = "修改密码失败，请稍后再试",
                    ErrorCode = "CHANGE_PASSWORD_ERROR"
                };
            }
        }

        /// <summary>
        /// 重置密码
        /// </summary>
        public async Task<ResetPasswordResult> ResetPasswordAsync(string userId, string newPassword)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return new ResetPasswordResult
                    {
                        Success = false,
                        ErrorMessage = "用户不存在",
                        ErrorCode = "USER_NOT_FOUND"
                    };
                }

                // 生成重置令牌
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                
                // 执行密码重置
                var result = await _userManager.ResetPasswordAsync(user, resetToken, newPassword);
                if (!result.Succeeded)
                {
                    return new ResetPasswordResult
                    {
                        Success = false,
                        ErrorMessage = "重置密码失败",
                        ErrorCode = "RESET_PASSWORD_FAILED"
                    };
                }

                _logger.LogInformation($"用户 {user.UserName} 重置密码成功");

                return new ResetPasswordResult
                {
                    Success = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "重置密码时发生错误");
                return new ResetPasswordResult
                {
                    Success = false,
                    ErrorMessage = "重置密码失败，请稍后再试",
                    ErrorCode = "RESET_PASSWORD_ERROR"
                };
            }
        }

        /// <summary>
        /// 检查用户名是否已存在
        /// </summary>
        public async Task<bool> UserNameExistsAsync(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return false;
            }

            var user = await _userManager.FindByNameAsync(userName);
            return user != null;
        }

        /// <summary>
        /// 检查邮箱是否已存在
        /// </summary>
        public async Task<bool> EmailExistsAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            var user = await _userManager.FindByEmailAsync(email);
            return user != null;
        }

        /// <summary>
        /// 通过用户名或邮箱查找用户
        /// </summary>
        private async Task<User?> FindUserByNameOrEmailAsync(string userNameOrEmail)
        {
            if (string.IsNullOrWhiteSpace(userNameOrEmail))
            {
                return null;
            }

            // 先尝试按用户名查找
            var user = await _userManager.FindByNameAsync(userNameOrEmail);
            
            // 如果找不到，再尝试按邮箱查找
            if (user == null && userNameOrEmail.Contains("@"))
            {
                user = await _userManager.FindByEmailAsync(userNameOrEmail);
            }

            return user;
        }

        /// <summary>
        /// 构建用户信息
        /// </summary>
        private async Task<UserInfo> BuildUserInfoAsync(User user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var permissions = await _permissionService.GetUserPermissionsAsync(user.Id);

            return new UserInfo
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                RealName = user.RealName,
                Avatar = user.Avatar,
                IsEnabled = user.IsEnabled,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt,
                Permissions = permissions.ToList(),
                Roles = roles.ToList()
            };
        }

        /// <summary>
        /// 验证登录请求
        /// </summary>
        private (bool IsValid, string ErrorMessage, List<string> ValidationErrors) ValidateLoginRequest(LoginRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.UserNameOrEmail))
            {
                errors.Add("用户名或邮箱不能为空");
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                errors.Add("密码不能为空");
            }

            if (errors.Any())
            {
                return (false, "输入参数无效", errors);
            }

            return (true, string.Empty, new List<string>());
        }

        /// <summary>
        /// 验证注册请求
        /// </summary>
        private (bool IsValid, string ErrorMessage, List<string> ValidationErrors) ValidateRegisterRequest(RegisterRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                errors.Add("用户名不能为空");
            }
            else if (request.UserName.Length < 3 || request.UserName.Length > 50)
            {
                errors.Add("用户名长度必须在3-50个字符之间");
            }
            else if (!Regex.IsMatch(request.UserName, @"^[a-zA-Z0-9_]+$"))
            {
                errors.Add("用户名只能包含字母、数字和下划线");
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                errors.Add("邮箱不能为空");
            }
            else if (!Regex.IsMatch(request.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errors.Add("邮箱格式不正确");
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                errors.Add("密码不能为空");
            }
            else if (request.Password.Length < 6)
            {
                errors.Add("密码长度不能少于6个字符");
            }

            if (request.Password != request.ConfirmPassword)
            {
                errors.Add("两次输入的密码不一致");
            }

            if (errors.Any())
            {
                return (false, "输入参数无效", errors);
            }

            return (true, string.Empty, new List<string>());
        }
    }
}