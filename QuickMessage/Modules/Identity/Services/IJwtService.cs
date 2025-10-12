using System.Security.Claims;
using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.DTOs.Auth;

namespace QuickMessage.Modules.Identity.Services
{
    /// <summary>
    /// JWT服务接口
    /// 提供JWT令牌的生成、验证和刷新功能
    /// </summary>
    public interface IJwtService
    {
        /// <summary>
        /// 生成访问令牌
        /// </summary>
        /// <param name="user">用户信息</param>
        /// <param name="permissions">用户权限列表</param>
        /// <returns>JWT访问令牌</returns>
        Task<string> GenerateAccessTokenAsync(User user, IEnumerable<string> permissions);

        /// <summary>
        /// 生成刷新令牌
        /// </summary>
        /// <param name="user">用户信息</param>
        /// <returns>刷新令牌</returns>
        Task<string> GenerateRefreshTokenAsync(User user);

        /// <summary>
        /// 验证访问令牌
        /// </summary>
        /// <param name="token">访问令牌</param>
        /// <returns>令牌验证结果</returns>
        Task<TokenValidationResult> ValidateAccessTokenAsync(string token);

        /// <summary>
        /// 验证刷新令牌
        /// </summary>
        /// <param name="token">刷新令牌</param>
        /// <returns>令牌验证结果</returns>
        Task<TokenValidationResult> ValidateRefreshTokenAsync(string token);

        /// <summary>
        /// 从令牌中提取用户ID
        /// </summary>
        /// <param name="token">访问令牌</param>
        /// <returns>用户ID，提取失败返回null</returns>
        string? ExtractUserIdFromToken(string token);

        /// <summary>
        /// 从令牌中提取用户权限
        /// </summary>
        /// <param name="token">访问令牌</param>
        /// <returns>用户权限列表</returns>
        IEnumerable<string> ExtractPermissionsFromToken(string token);

        /// <summary>
        /// 撤销用户的所有令牌
        /// </summary>
        /// <param name="userId">用户ID</param>
        Task RevokeUserTokensAsync(string userId);

        /// <summary>
        /// 检查令牌是否已被撤销
        /// </summary>
        /// <param name="token">令牌</param>
        /// <returns>是否已被撤销</returns>
        Task<bool> IsTokenRevokedAsync(string token);
    }

}
