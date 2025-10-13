# QuickMessage 身份认证模块

## 概述

QuickMessage 身份认证模块是一个基于 ASP.NET Core Identity 的完整身份认证和授权解决方案，提供了用户管理、角色管理、权限管理、JWT 令牌管理和审计日志等功能。该模块采用模块化设计，可以轻松集成到任何ASP.NET Core应用程序中。

## 特性

- **完整的身份认证系统**：基于ASP.NET Core Identity，支持用户注册、登录、密码重置等功能
- **灵活的权限管理**：基于角色的访问控制(RBAC)，支持细粒度权限控制
- **JWT令牌管理**：支持访问令牌和刷新令牌机制，令牌撤销和黑名单功能
- **全面的审计日志**：记录所有关键操作，支持日志查询、统计和导出
- **模块化设计**：可轻松扩展，其他模块可以注册自己的权限提供者
- **高性能缓存**：权限检查结果缓存，提高系统响应速度
- **安全最佳实践**：密码策略、账户锁定、敏感操作记录等安全机制

## 主要功能

### 1. 用户管理
- 用户注册、登录、登出
- 用户信息管理
- 密码管理和重置
- 用户状态管理（启用/禁用）
- 用户角色分配

### 2. 角色管理
- 角色创建、编辑、删除
- 角色权限分配
- 角色用户管理
- 角色层级和类型管理

### 3. 权限管理
- 基于资源的权限控制
- 权限分组和层级管理
- 动态权限检查
- 权限缓存机制

### 4. JWT 令牌管理
- JWT 访问令牌生成和验证
- 刷新令牌机制
- 令牌撤销和黑名单
- 令牌自动续期

### 5. 审计日志
- 完整的操作审计
- 敏感操作记录
- 日志查询和统计
- 日志导出和清理

## 快速开始

### 1. 注册服务

在 `Program.cs` 中注册身份认证模块：

```csharp
using QuickMessage.Modules.Identity.Extensions;

// 创建数据库上下文
public class ApplicationDbContext : IdentityDbContext<User, Role, string>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // 配置实体映射
        builder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            // 其他配置...
        });
        
        builder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles");
            // 其他配置...
        });
        
        builder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            // 其他配置...
        });
    }
}

var builder = WebApplication.CreateBuilder(args);

// 配置数据库连接
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 注册身份认证模块
builder.Services.AddIdentityModule<ApplicationDbContext>();

// 配置 JWT 认证
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!))
    };
});

var app = builder.Build();

// 使用认证和授权中间件
app.UseAuthentication();
app.UseAuthorization();

app.Run();
```

### 2. 配置文件

在 `appsettings.json` 中添加配置：

```json
{
  "JwtSettings": {
    "SecretKey": "your-very-long-and-secure-secret-key-here",
    "Issuer": "QuickMessage",
    "Audience": "QuickMessage",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  },
  "IdentitySettings": {
    "Password": {
      "RequireDigit": true,
      "RequireLowercase": true,
      "RequireUppercase": true,
      "RequireNonAlphanumeric": false,
      "RequiredLength": 6,
      "RequiredUniqueChars": 1
    },
    "User": {
      "RequireUniqueEmail": true
    },
    "Lockout": {
      "DefaultLockoutTimeSpan": "00:05:00",
      "MaxFailedAccessAttempts": 5,
      "AllowedForNewUsers": true
    },
    "SignIn": {
      "RequireConfirmedEmail": false,
      "RequireConfirmedPhoneNumber": false
    }
  },
  "AuditLogSettings": {
    "Enabled": true,
    "RetentionDays": 90,
    "LogSuccessfulOperations": true,
    "LogFailedOperations": true,
    "LogSensitiveOperations": true,
    "ExcludeHttpMethods": [ "GET", "HEAD", "OPTIONS" ],
    "ExcludePaths": [ "/api/health", "/api/ping" ]
  },
  "CacheSettings": {
    "UserPermissionsCacheDuration": "00:10:00",
    "RolePermissionsCacheDuration": "00:30:00",
    "PermissionCheckCacheDuration": "00:05:00"
  },
  "SecuritySettings": {
    "EnableCORS": true,
    "AllowedOrigins": [ "http://localhost:3000", "https://localhost:3001" ],
    "EnableRateLimiting": true,
    "RateLimitPerMinute": 100,
    "EnableCSRF": true,
    "EnableXSSProtection": true,
    "EnableContentTypeProtection": true
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=app.db"
  }
}
```

### 3. 创建数据库

运行以下命令创建数据库和表：

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. 数据库配置

为了正确映射所有实体，请在您的 `DbContext` 中添加以下配置：

```csharp
protected override void OnModelCreating(ModelBuilder builder)
{
    base.OnModelCreating(builder);
    
    // 配置User实体
    builder.Entity<User>(entity =>
    {
        entity.ToTable("Users");
        entity.Property(u => u.RealName).HasMaxLength(100);
        entity.Property(u => u.Avatar).HasMaxLength(500);
        entity.Property(u => u.PhoneNumber).HasMaxLength(20);
        entity.Property(u => u.Department).HasMaxLength(100);
        entity.Property(u => u.Position).HasMaxLength(100);
        entity.Property(u => u.Address).HasMaxLength(500);
        entity.Property(u => u.Remark).HasMaxLength(500);
        entity.Property(u => u.ExtraPermissions).HasMaxLength(2000);
        entity.Property(u => u.Preferences).HasMaxLength(2000);
        entity.HasIndex(u => u.UserName).IsUnique();
        entity.HasIndex(u => u.Email).IsUnique();
    });
    
    // 配置Role实体
    builder.Entity<Role>(entity =>
    {
        entity.ToTable("Roles");
        entity.Property(r => r.DisplayName).HasMaxLength(100);
        entity.Property(r => r.Description).HasMaxLength(500);
        entity.Property(r => r.Icon).HasMaxLength(100);
        entity.Property(r => r.Color).HasMaxLength(20);
        entity.Property(r => r.Permissions).HasMaxLength(2000);
        entity.Property(r => r.ExtendedProperties).HasMaxLength(2000);
        entity.HasIndex(r => r.Name).IsUnique();
    });
    
    // 配置AuditLog实体
    builder.Entity<AuditLog>(entity =>
    {
        entity.ToTable("AuditLogs");
        entity.HasKey(a => a.Id);
        entity.Property(a => a.Action).HasMaxLength(100);
        entity.Property(a => a.Description).HasMaxLength(500);
        entity.Property(a => a.Module).HasMaxLength(50);
        entity.Property(a => a.EntityType).HasMaxLength(100);
        entity.Property(a => a.EntityId).HasMaxLength(50);
        entity.Property(a => a.Result).HasMaxLength(20);
        entity.Property(a => a.ErrorMessage).HasMaxLength(1000);
        entity.Property(a => a.IpAddress).HasMaxLength(45);
        entity.Property(a => a.UserAgent).HasMaxLength(500);
        entity.Property(a => a.RequestPath).HasMaxLength(500);
        entity.Property(a => a.RequestMethod).HasMaxLength(10);
        entity.HasIndex(a => a.UserId);
        entity.HasIndex(a => a.Action);
        entity.HasIndex(a => a.Module);
        entity.HasIndex(a => a.CreatedAt);
        entity.HasIndex(a => a.IsSensitive);
    });
}
```

## 示例文件

本模块提供了两个示例文件，位于 `Examples/` 文件夹中：

### 1. Program.cs
这是一个完整的独立应用程序示例，展示了如何从头开始创建一个使用身份认证模块的应用程序。**注意**：这只是一个示例文件，不是项目的实际Program.cs文件，请不要与项目根目录的Program.cs文件混淆。

### 2. SimpleStartup.cs
这是一个简化的启动类示例，展示了如何将身份认证模块集成到现有的ASP.NET Core应用程序中。它提供了配置服务和中间件的方法，可以直接复制到现有的Startup类或Program.cs中使用。

这两个示例文件的主要区别：
- `Program.cs` 是一个完整的独立应用程序示例
- `SimpleStartup.cs` 是一个简化的集成示例，适合现有项目参考

### 使用提示

如果您想在现有项目中集成身份认证模块，建议参考 `SimpleStartup.cs` 文件。

如果您想创建一个全新的使用身份认证模块的应用程序，可以参考 `Program.cs` 文件。

**重要提示**：示例文件仅用于学习和参考目的，实际使用时请根据您的项目需求进行适当修改。

## 使用示例

### 1. 用户认证

#### 登录

```csharp
// POST /api/auth/login
{
  "userNameOrEmail": "admin",
  "password": "password123",
  "rememberMe": true
}

// 响应
{
  "success": true,
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "abc123...",
  "expiresAt": "2023-12-01T12:00:00Z",
  "user": {
    "id": "user123",
    "userName": "admin",
    "email": "admin@example.com",
    "permissions": ["identity.users.view", "identity.users.create"]
  }
}
```

#### 刷新令牌

```csharp
// POST /api/auth/refresh-token
{
  "refreshToken": "abc123..."
}

// 响应
{
  "success": true,
  "accessToken": "new-access-token...",
  "refreshToken": "new-refresh-token...",
  "expiresAt": "2023-12-01T12:00:00Z"
}
```

### 2. 权限验证

#### 使用特性验证权限

```csharp
[ApiController]
[Route("api/[controller]")]
public class MessageController : ControllerBase
{
    [HttpGet]
    [RequirePermission(IdentityPermissions.Users.View)]
    public IActionResult GetMessages()
    {
        // 只有拥有 identity.users.view 权限的用户才能访问
        return Ok();
    }

    [HttpPost]
    [RequirePermission("message.send", MatchMode = PermissionMatchMode.Any)]
    public IActionResult SendMessage([FromBody] SendMessageRequest request)
    {
        // 拥有 message.send 权限的用户即可访问
        return Ok();
    }
}
```

#### 手动验证权限

```csharp
public class MessageService
{
    private readonly IPermissionService _permissionService;

    public MessageService(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    public async Task<bool> CanUserSendMessage(string userId)
    {
        return await _permissionService.HasPermissionAsync(userId, "message.send");
    }
}
```

### 3. 用户管理

#### 创建用户

```csharp
// POST /api/user
{
  "userName": "newuser",
  "email": "newuser@example.com",
  "password": "password123",
  "realName": "New User",
  "isEnabled": true,
  "roles": ["User"]
}
```

#### 更新用户

```csharp
// PUT /api/user/{id}
{
  "email": "updated@example.com",
  "realName": "Updated Name",
  "isEnabled": true
}
```

### 4. 角色管理

#### 创建角色

```csharp
// POST /api/role
{
  "name": "Manager",
  "displayName": "管理员",
  "description": "系统管理员角色",
  "isEnabled": true,
  "permissions": ["identity.users.view", "identity.users.create"]
}
```

#### 分配权限

```csharp
// POST /api/role/{id}/assign-permissions
{
  "permissions": ["identity.users.view", "identity.users.create", "identity.users.edit"]
}
```

### 5. 审计日志

#### 查询日志

```csharp
// GET /api/auditlog?page=1&pageSize=20&module=Identity

// 响应
{
  "success": true,
  "data": [
    {
      "id": "log123",
      "userName": "admin",
      "action": "CreateUser",
      "description": "创建用户 newuser",
      "module": "Identity",
      "result": "Success",
      "createdAt": "2023-12-01T10:00:00Z"
    }
  ],
  "pagination": {
    "page": 1,
    "pageSize": 20,
    "totalCount": 100,
    "totalPages": 5
  }
}
```

#### 记录自定义日志

```csharp
public class OrderService
{
    private readonly IAuditLogService _auditLogService;

    public OrderService(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    public async Task CreateOrder(CreateOrderRequest request, ClaimsPrincipal user)
    {
        try
        {
            // 创建订单逻辑...
            
            // 记录成功日志
            await _auditLogService.LogSuccessAsync(
                action: "CreateOrder",
                description: $"创建订单 {order.Id}",
                module: "Order",
                user: user,
                entityType: "Order",
                entityId: order.Id,
                newValues: new { order.Id, order.Amount, order.Status });
        }
        catch (Exception ex)
        {
            // 记录失败日志
            await _auditLogService.LogFailureAsync(
                action: "CreateOrder",
                description: $"创建订单失败",
                module: "Order",
                errorMessage: ex.Message,
                user: user);
            
            throw;
        }
    }
}
```

## 权限系统扩展

### 1. 创建自定义权限提供者

```csharp
public class MessagePermissionProvider : IPermissionProvider
{
    public string Group => "Message";
    public string GroupDisplayName => "消息管理";
    public int Priority => 50;

    public IEnumerable<string> GetPermissions()
    {
        return GetPermissionDescriptors().Select(p => p.Name);
    }

    public IEnumerable<PermissionDescriptor> GetPermissionDescriptors()
    {
        return new List<PermissionDescriptor>
        {
            new PermissionDescriptor
            {
                Name = "message.send",
                DisplayName = "发送消息",
                Description = "允许用户发送消息",
                Group = Group,
                Order = 1
            },
            new PermissionDescriptor
            {
                Name = "message.receive",
                DisplayName = "接收消息",
                Description = "允许用户接收消息",
                Group = Group,
                Order = 2
            }
        };
    }
}
```

### 2. 注册权限提供者

```csharp
// 在 Program.cs 中注册
builder.Services.AddPermissionProvider<MessagePermissionProvider>();
```

### 3. 定义权限常量

```csharp
public static class MessagePermissions
{
    public static class Send
    {
        public const string Text = "message.send.text";
        public const string Image = "message.send.image";
        public const string File = "message.send.file";
    }

    public static class Receive
    {
        public const string Basic = "message.receive.basic";
        public const string Offline = "message.receive.offline";
    }
}
```

## 最佳实践

### 1. 安全性

- 使用强密码策略
- 启用多因素认证
- 定期轮换 JWT 密钥
- 记录敏感操作日志
- 实施访问频率限制

### 2. 性能优化

- 启用权限缓存
- 使用异步操作
- 定期清理过期日志
- 优化数据库查询

### 3. 可维护性

- 使用权限常量而非硬编码字符串
- 实施统一的错误处理
- 编写单元测试
- 定期备份数据

## 常见问题

### 1. 如何处理权限变更后的缓存失效？

权限服务会在权限变更时自动清除相关缓存：

```csharp
// 分配角色权限时会自动清除缓存
await _permissionService.AssignPermissionsToRoleAsync(roleId, permissions);

// 也可以手动清除缓存
if (_permissionService is PermissionService permissionService)
{
    permissionService.ClearAllPermissionCache();
}
```

### 2. 如何实现动态权限检查？

```csharp
// 在运行时检查权限
var hasPermission = await _permissionService.HasPermissionAsync(userId, "some.permission");

// 检查多个权限（需要全部拥有）
var hasAllPermissions = await _permissionService.HasAllPermissionsAsync(userId, 
    "perm1", "perm2", "perm3");

// 检查多个权限（拥有任一即可）
var hasAnyPermission = await _permissionService.HasAnyPermissionAsync(userId, 
    "perm1", "perm2", "perm3");
```

### 3. 如何处理令牌过期？

```csharp
// 使用刷新令牌获取新的访问令牌
var result = await _authService.RefreshTokenAsync(refreshToken);

if (result.Success)
{
    // 使用新的令牌
    var newAccessToken = result.AccessToken;
    var newRefreshToken = result.RefreshToken;
}
```

## 功能特性详解

### 1. 用户管理功能

用户管理功能提供了完整的用户生命周期管理：

- **用户注册**：支持邮箱验证、用户名唯一性检查
- **用户登录**：支持用户名或邮箱登录，失败次数限制和账户锁定
- **用户信息管理**：包括基本资料、头像、部门、职位等信息
- **密码管理**：密码修改、重置、强度验证
- **用户状态管理**：启用/禁用用户账户
- **用户角色分配**：支持多角色分配和移除

### 2. 角色管理功能

角色管理实现了灵活的基于角色的访问控制：

- **角色创建和编辑**：支持角色名称、显示名称、描述、图标等属性
- **角色类型管理**：普通角色、管理角色、系统角色
- **角色层级**：支持角色级别和排序
- **角色权限分配**：灵活的权限分配和移除
- **角色用户管理**：查看和管理角色下的用户
- **内置角色保护**：防止删除系统内置角色

### 3. 权限管理功能

权限管理系统提供了细粒度的权限控制：

- **权限定义**：支持模块化的权限定义和注册
- **权限分组**：按模块对权限进行分组管理
- **权限层级**：支持父子权限关系
- **权限检查**：高效的权限验证和缓存机制
- **权限提供者**：其他模块可以注册自己的权限提供者
- **动态权限**：支持运行时权限检查和更新

### 4. JWT令牌管理

JWT令牌系统提供了安全的无状态认证：

- **访问令牌**：短期有效的JWT访问令牌
- **刷新令牌**：长期有效的刷新令牌机制
- **令牌验证**：完整的令牌验证和错误处理
- **令牌撤销**：支持令牌撤销和黑名单
- **令牌缓存**：令牌信息缓存提高性能
- **令牌自动续期**：支持令牌自动续期机制

### 5. 审计日志系统

审计日志系统提供了全面的操作记录：

- **操作记录**：记录所有关键操作和变更
- **敏感操作标记**：特别标记敏感操作和系统操作
- **详细日志**：记录操作前后的数据变更
- **日志查询**：支持多条件组合查询
- **统计分析**：提供多维度的统计分析
- **日志导出**：支持日志数据导出
- **自动清理**：自动清理过期日志（保留敏感日志）

### 6. 安全特性

模块内置了多种安全特性：

- **密码策略**：强密码要求、密码历史记录
- **账户锁定**：多次失败登录后自动锁定
- **敏感操作记录**：记录所有敏感操作
- **IP地址记录**：记录操作来源IP
- **访问频率限制**：防止暴力攻击
- **CORS保护**：跨域请求保护
- **XSS保护**：跨站脚本攻击保护

## API接口总览

### 认证相关API

| 方法 | 路径 | 描述 | 权限要求 |
|------|------|------|----------|
| POST | `/api/auth/login` | 用户登录 | 无 |
| POST | `/api/auth/register` | 用户注册 | 无 |
| POST | `/api/auth/refresh-token` | 刷新令牌 | 无 |
| POST | `/api/auth/logout` | 用户登出 | 已认证 |
| POST | `/api/auth/change-password` | 修改密码 | 已认证 |
| GET | `/api/auth/check-username` | 检查用户名 | 无 |
| GET | `/api/auth/check-email` | 检查邮箱 | 无 |
| GET | `/api/auth/profile` | 获取当前用户信息 | 已认证 |

### 用户管理API

| 方法 | 路径 | 描述 | 权限要求 |
|------|------|------|----------|
| GET | `/api/user` | 获取用户列表 | `identity.users.view` |
| GET | `/api/user/{id}` | 获取用户详情 | `identity.users.view` |
| POST | `/api/user` | 创建用户 | `identity.users.create` |
| PUT | `/api/user/{id}` | 更新用户 | `identity.users.edit` |
| DELETE | `/api/user/{id}` | 删除用户 | `identity.users.delete` |
| POST | `/api/user/{id}/reset-password` | 重置密码 | `identity.users.reset_password` |
| POST | `/api/user/{id}/toggle-status` | 启用/禁用用户 | `identity.users.disable` |
| GET | `/api/user/current` | 获取当前用户 | 已认证 |

### 角色管理API

| 方法 | 路径 | 描述 | 权限要求 |
|------|------|------|----------|
| GET | `/api/role` | 获取角色列表 | `identity.roles.view` |
| GET | `/api/role/{id}` | 获取角色详情 | `identity.roles.view` |
| POST | `/api/role` | 创建角色 | `identity.roles.create` |
| PUT | `/api/role/{id}` | 更新角色 | `identity.roles.edit` |
| DELETE | `/api/role/{id}` | 删除角色 | `identity.roles.delete` |
| POST | `/api/role/{id}/assign-permissions` | 分配权限 | `identity.roles.assign_permissions` |
| GET | `/api/role/{id}/permissions` | 获取角色权限 | `identity.roles.view` |
| GET | `/api/role/permissions` | 获取所有可用权限 | `identity.permissions.view` |

### 权限管理API

| 方法 | 路径 | 描述 | 权限要求 |
|------|------|------|----------|
| GET | `/api/permission` | 获取所有权限 | `identity.permissions.view` |
| GET | `/api/permission/group/{group}` | 按分组获取权限 | `identity.permissions.view` |
| GET | `/api/permission/groups` | 获取所有权限分组 | `identity.permissions.view` |
| GET | `/api/permission/my-permissions` | 获取当前用户权限 | 已认证 |
| POST | `/api/permission/check` | 检查权限 | 已认证 |
| POST | `/api/permission/refresh-cache` | 刷新权限缓存 | `identity.system.admin` |

### 审计日志API

| 方法 | 路径 | 描述 | 权限要求 |
|------|------|------|----------|
| GET | `/api/auditlog` | 获取审计日志列表 | `identity.audit_logs.view` |
| GET | `/api/auditlog/{id}` | 获取审计日志详情 | `identity.audit_logs.view` |
| DELETE | `/api/auditlog/{id}` | 删除审计日志 | `identity.system.admin` |
| POST | `/api/auditlog/batch-delete` | 批量删除审计日志 | `identity.system.admin` |
| POST | `/api/auditlog/cleanup` | 清理过期日志 | `identity.system.admin` |
| GET | `/api/auditlog/statistics` | 获取统计信息 | `identity.audit_logs.view` |
| POST | `/api/auditlog/export` | 导出审计日志 | `identity.audit_logs.export` |

## 常见问题与解决方案

### 1. 如何添加自定义权限？

其他模块可以通过实现 `IPermissionProvider` 接口来注册自己的权限：

```csharp
public class MessagePermissionProvider : IPermissionProvider
{
    public string Group => "Message";
    public string GroupDisplayName => "消息管理";
    public int Priority => 50;

    public IEnumerable<string> GetPermissions()
    {
        return GetPermissionDescriptors().Select(p => p.Name);
    }

    public IEnumerable<PermissionDescriptor> GetPermissionDescriptors()
    {
        return new List<PermissionDescriptor>
        {
            new PermissionDescriptor
            {
                Name = "message.send",
                DisplayName = "发送消息",
                Description = "允许用户发送消息",
                Group = Group,
                Order = 1
            }
        };
    }
}

// 在Program.cs中注册
builder.Services.AddPermissionProvider<MessagePermissionProvider>();
```

### 2. 如何实现自定义权限验证逻辑？

如果需要自定义权限验证逻辑，可以实现 `IPermissionService` 接口：

```csharp
public class CustomPermissionService : IPermissionService
{
    // 实现接口方法...
}

// 在Program.cs中注册
builder.Services.AddScoped<IPermissionService, CustomPermissionService>();
```

### 3. 如何配置数据库连接？

模块支持多种数据库，只需在配置文件中设置连接字符串：

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=app.db",                    // SQLite
    "SqlServerConnection": "Server=...;Database=...",              // SQL Server
    "MySqlConnection": "Server=...;Database=...",                  // MySQL
    "PostgreSqlConnection": "Host=...;Database=..."                // PostgreSQL
  }
}
```

### 4. 如何启用审计日志？

审计日志默认启用，可以通过配置调整：

```json
{
  "AuditLogSettings": {
    "Enabled": true,
    "RetentionDays": 90,
    "LogSuccessfulOperations": true,
    "LogFailedOperations": true,
    "LogSensitiveOperations": true,
    "ExcludeHttpMethods": [ "GET", "HEAD", "OPTIONS" ],
    "ExcludePaths": [ "/api/health", "/api/ping" ]
  }
}
```

### 5. 如何配置JWT设置？

JWT设置可以通过配置文件调整：

```json
{
  "JwtSettings": {
    "SecretKey": "your-secret-key",
    "Issuer": "QuickMessage",
    "Audience": "QuickMessage",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
```

## 性能优化建议

1. **启用权限缓存**：确保 `CacheSettings` 配置正确，提高权限检查性能
2. **数据库索引**：确保在用户名、邮箱、角色名称等字段上创建索引
3. **定期清理日志**：配置自动清理过期审计日志，避免数据库膨胀
4. **异步操作**：所有数据库操作都使用异步方法
5. **连接池**：合理配置数据库连接池大小

## 安全最佳实践

1. **强密码策略**：启用密码复杂度要求
2. **定期更换密钥**：定期更换JWT密钥
3. **HTTPS**：在生产环境中使用HTTPS
4. **敏感数据保护**：敏感操作记录和审计
5. **最小权限原则**：用户只拥有必要的最小权限
6. **定期备份**：定期备份数据库和配置

## 版本历史

- **v1.0.0**: 初始版本，包含基础的用户、角色和权限管理功能
- **v1.1.0**: 添加 JWT 令牌管理和审计日志功能
- **v1.2.0**: 优化性能，添加权限缓存机制
- **v1.3.0**: 增强用户和角色模型，添加更多字段
- **v1.4.0**: 完善审计日志功能，添加统计和导出功能
- **v1.5.0**: 添加权限验证特性和高级安全功能
- **v1.6.0**: 完善API文档和配置示例，添加性能优化

## 许可证

本项目采用 MIT 许可证。详情请参阅 LICENSE 文件。