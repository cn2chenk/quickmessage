# QuickMessage 身份认证模块

## 概述

QuickMessage 身份认证模块是一个基于 ASP.NET Core Identity 的完整身份认证和授权解决方案，提供了用户管理、角色管理、权限管理、JWT 令牌管理和审计日志等功能。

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

## 版本历史

- **v1.0.0**: 初始版本，包含基础的用户、角色和权限管理功能
- **v1.1.0**: 添加 JWT 令牌管理和审计日志功能
- **v1.2.0**: 优化性能，添加权限缓存机制
- **v1.3.0**: 增强用户和角色模型，添加更多字段
- **v1.4.0**: 完善审计日志功能，添加统计和导出功能

## 许可证

本项目采用 MIT 许可证。详情请参阅 LICENSE 文件。