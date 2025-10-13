using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using QuickMessage.Infrastructure.Common.Utils;
using QuickMessage.Modules.Identity.Models;
using QuickMessage.Modules.Identity.DTOs.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace QuickMessage.Modules.Identity.Services
{
    /// <summary>
    /// JWT服务实现
    /// 提供JWT令牌的生成、验证和刷新功能
    /// </summary>
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<JwtService> _logger;
        private readonly IMemoryCache _cache;
        private readonly JwtSecurityTokenHandler _tokenHandler;

        // JWT配置
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _accessTokenExpirationMinutes;
        private readonly int _refreshTokenExpirationDays;

        public JwtService(
            IConfiguration configuration,
            ILogger<JwtService> logger,
            IMemoryCache cache)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _tokenHandler = new JwtSecurityTokenHandler();

            // 从配置中读取JWT设置
            _secretKey = _configuration["JwtSettings:SecretKey"] ?? 
                        throw new InvalidOperationException("JWT SecretKey 未配置");
            _issuer = _configuration["JwtSettings:Issuer"] ?? "QuickMessage";
            _audience = _configuration["JwtSettings:Audience"] ?? "QuickMessage";
            _accessTokenExpirationMinutes = int.Parse(_configuration["JwtSettings:AccessTokenExpirationMinutes"] ?? "60");
            _refreshTokenExpirationDays = int.Parse(_configuration["JwtSettings:RefreshTokenExpirationDays"] ?? "7");
        }

        /// <summary>
        /// 生成访问令牌
        /// </summary>
        public Task<string> GenerateAccessTokenAsync(User user, IEnumerable<string> permissions)
        {
            try
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                    new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                    new Claim("real_name", user.RealName ?? string.Empty),
                    new Claim("avatar", user.Avatar ?? string.Empty),
                    new Claim("is_enabled", user.IsEnabled.ToString()),
                    new Claim("jti", Guid.NewGuid().ToString()),
                    new Claim("iat", new DateTimeOffset(DateTimeUtils.Now).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
                };

                // 添加权限声明
                if (permissions != null && permissions.Any())
                {
                    // 将权限列表序列化为JSON字符串，避免声明过多
                    var permissionsJson = JsonSerializer.Serialize(permissions);
                    claims.Add(new Claim("permissions", permissionsJson));
                }

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTimeUtils.Now.AddMinutes(_accessTokenExpirationMinutes),
                    SigningCredentials = credentials,
                    Issuer = _issuer,
                    Audience = _audience
                };

                var token = _tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = _tokenHandler.WriteToken(token);

                _logger.LogInformation($"为用户 {user.UserName} 生成访问令牌成功");
                return Task.FromResult(tokenString);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"生成访问令牌失败，UserId: {user.Id}");
                throw;
            }
        }

        /// <summary>
        /// 生成刷新令牌
        /// </summary>
        public Task<string> GenerateRefreshTokenAsync(User user)
        {
            try
            {
                // 生成随机刷新令牌
                var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
                
                // 缓存刷新令牌信息
                var cacheKey = $"RefreshToken:{refreshToken}";
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(_refreshTokenExpirationDays)
                };
                
                var tokenInfo = new RefreshTokenInfo
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    CreatedAt = DateTimeUtils.Now,
                    ExpiresAt = DateTimeUtils.Now.AddDays(_refreshTokenExpirationDays)
                };
                
                _cache.Set(cacheKey, tokenInfo, cacheOptions);
                
                _logger.LogInformation($"为用户 {user.UserName} 生成刷新令牌成功");
                return Task.FromResult(refreshToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"生成刷新令牌失败，UserId: {user.Id}");
                throw;
            }
        }

        /// <summary>
        /// 验证访问令牌
        /// </summary>
        public async Task<QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult> ValidateAccessTokenAsync(string token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    return new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "令牌不能为空"
                    };
                }

                // 检查令牌是否已被撤销
                if (await IsTokenRevokedAsync(token))
                {
                    return new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "令牌已被撤销"
                    };
                }

                var tokenValidationParameters = CreateTokenValidationParameters();
                var principal = _tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken validatedToken);

                if (validatedToken is JwtSecurityToken jwtToken)
                {
                    var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
                    var userName = principal.FindFirstValue(ClaimTypes.Name);
                    var permissionsClaim = principal.FindFirstValue("permissions");
                    var permissions = string.IsNullOrWhiteSpace(permissionsClaim)
                        ? new List<string>()
                        : JsonSerializer.Deserialize<List<string>>(permissionsClaim) ?? new List<string>();

                    return new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                    {
                        IsValid = true,
                        UserId = userId,
                        UserName = userName,
                        Permissions = permissions,
                        Expiration = jwtToken.ValidTo,
                        IssuedAt = jwtToken.IssuedAt
                    };
                }

                return new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "无效的令牌格式"
                };
            }
            catch (SecurityTokenExpiredException)
            {
                return new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "令牌已过期"
                };
            }
            catch (SecurityTokenInvalidSignatureException)
            {
                return new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "令牌签名无效"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "验证访问令牌时发生错误");
                return new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "令牌验证失败"
                };
            }
        }

        /// <summary>
        /// 验证刷新令牌
        /// </summary>
        public Task<QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult> ValidateRefreshTokenAsync(string token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    return Task.FromResult(new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "刷新令牌不能为空"
                    });
                }

                var cacheKey = $"RefreshToken:{token}";
                if (!_cache.TryGetValue(cacheKey, out RefreshTokenInfo? tokenInfo) || tokenInfo == null)
                {
                    return Task.FromResult(new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "刷新令牌不存在或已过期"
                    });
                }

                if (tokenInfo.ExpiresAt < DateTimeUtils.Now)
                {
                    // 清除过期的刷新令牌
                    _cache.Remove(cacheKey);
                    return Task.FromResult(new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                    {
                        IsValid = false,
                        ErrorMessage = "刷新令牌已过期"
                    });
                }

                return Task.FromResult(new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                {
                    IsValid = true,
                    UserId = tokenInfo.UserId,
                    UserName = tokenInfo.UserName,
                    Expiration = tokenInfo.ExpiresAt,
                    IssuedAt = tokenInfo.CreatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "验证刷新令牌时发生错误");
                return Task.FromResult(new QuickMessage.Modules.Identity.DTOs.Auth.TokenValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "刷新令牌验证失败"
                });
            }
        }

        /// <summary>
        /// 从令牌中提取用户ID
        /// </summary>
        public string? ExtractUserIdFromToken(string token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    return null;
                }

                var jwtToken = _tokenHandler.ReadJwtToken(token);
                return jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "从令牌中提取用户ID时发生错误");
                return null;
            }
        }

        /// <summary>
        /// 从令牌中提取用户权限
        /// </summary>
        public IEnumerable<string> ExtractPermissionsFromToken(string token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    return new List<string>();
                }

                var jwtToken = _tokenHandler.ReadJwtToken(token);
                var permissionsClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "permissions")?.Value;
                
                if (string.IsNullOrWhiteSpace(permissionsClaim))
                {
                    return new List<string>();
                }

                return JsonSerializer.Deserialize<List<string>>(permissionsClaim) ?? new List<string>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "从令牌中提取用户权限时发生错误");
                return new List<string>();
            }
        }

        /// <summary>
        /// 撤销用户的所有令牌
        /// </summary>
        public Task RevokeUserTokensAsync(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return Task.CompletedTask;
                }

                // 将用户ID添加到撤销列表，设置过期时间为当前最长令牌有效期
                var cacheKey = $"RevokedTokens:{userId}";
                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(_refreshTokenExpirationDays)
                };
                
                _cache.Set(cacheKey, DateTimeUtils.Now, cacheOptions);
                
                _logger.LogInformation($"已撤销用户 {userId} 的所有令牌");
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"撤销用户令牌时发生错误，UserId: {userId}");
                throw;
            }
        }

        /// <summary>
        /// 检查令牌是否已被撤销
        /// </summary>
        public Task<bool> IsTokenRevokedAsync(string token)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    return Task.FromResult(true);
                }

                var userId = ExtractUserIdFromToken(token);
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return Task.FromResult(true);
                }

                var cacheKey = $"RevokedTokens:{userId}";
                return Task.FromResult(_cache.TryGetValue(cacheKey, out DateTime? revokedAt) && revokedAt.HasValue);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "检查令牌撤销状态时发生错误");
                return Task.FromResult(true); // 出错时默认为已撤销，保证安全
            }
        }

        /// <summary>
        /// 创建令牌验证参数
        /// </summary>
        private TokenValidationParameters CreateTokenValidationParameters()
        {
            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _issuer,
                ValidateAudience = true,
                ValidAudience = _audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey))
            };
        }
    }

    /// <summary>
    /// 刷新令牌信息
    /// </summary>
    internal class RefreshTokenInfo
    {
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}