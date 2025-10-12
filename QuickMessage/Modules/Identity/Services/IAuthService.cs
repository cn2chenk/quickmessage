using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.DTOs.Auth;

namespace QuickMessage.Modules.Identity.Services
{
    /// <summary>
    /// 认证服务接口
    /// 提供用户登录、注册、令牌管理等认证相关功能
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request">登录请求</param>
        /// <returns>登录结果</returns>
        Task<LoginResult> LoginAsync(LoginRequest request);

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="request">注册请求</param>
        /// <returns>注册结果</returns>
        Task<RegisterResult> RegisterAsync(RegisterRequest request);

        /// <summary>
        /// 刷新访问令牌
        /// </summary>
        /// <param name="refreshToken">刷新令牌</param>
        /// <returns>新的令牌对</returns>
        Task<TokenRefreshResult> RefreshTokenAsync(string refreshToken);

        /// <summary>
        /// 用户登出
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>登出结果</returns>
        Task<LogoutResult> LogoutAsync(string userId);

        /// <summary>
        /// 验证用户凭据
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <param name="password">密码</param>
        /// <returns>验证结果</returns>
        Task<CredentialValidationResult> ValidateCredentialsAsync(string userName, string password);

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="currentPassword">当前密码</param>
        /// <param name="newPassword">新密码</param>
        /// <returns>修改结果</returns>
        Task<ChangePasswordResult> ChangePasswordAsync(string userId, string currentPassword, string newPassword);

        /// <summary>
        /// 重置密码
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="newPassword">新密码</param>
        /// <returns>重置结果</returns>
        Task<ResetPasswordResult> ResetPasswordAsync(string userId, string newPassword);

        /// <summary>
        /// 检查用户名是否已存在
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <returns>是否存在</returns>
        Task<bool> UserNameExistsAsync(string userName);

        /// <summary>
        /// 检查邮箱是否已存在
        /// </summary>
        /// <param name="email">邮箱</param>
        /// <returns>是否存在</returns>
        Task<bool> EmailExistsAsync(string email);
    }

}
