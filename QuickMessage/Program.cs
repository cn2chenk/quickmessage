using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using QuickMessage.Infrastructure.Data;
using QuickMessage.Infrastructure.Database;
using QuickMessage.Modules.Identity.Data;
using QuickMessage.Modules.Identity.Extensions;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 配置日志
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// 获取连接字符串
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 1. 注册主数据库上下文（继承自 IdentityDbContext）
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(connectionString);

    // 开发环境启用敏感数据日志
    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
});

// 2. 注册 Identity 模块（使用 ApplicationDbContext）
builder.Services.AddIdentityModule<ApplicationDbContext>(builder.Configuration);


builder.Services.AddControllersWithViews();

// 配置 JWT 认证（用于 API 的 [Authorize] 生效）
var jwtSecret = builder.Configuration["JwtSettings:SecretKey"] ?? "";
var jwtIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "QuickMessage";
var jwtAudience = builder.Configuration["JwtSettings:Audience"] ?? "QuickMessage";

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
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ClockSkew = TimeSpan.Zero
    };
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();



// ==================== 数据库初始化 ====================
var shouldResetDatabase = builder.Configuration.GetValue<bool>("Database:ResetOnStartup", false);
var logger = app.Services.GetRequiredService<ILogger<Program>>();

logger.LogInformation("=".PadRight(60, '='));
logger.LogInformation("开始初始化数据库");
logger.LogInformation("环境: {Environment}", app.Environment.EnvironmentName);
logger.LogInformation("连接字符串: {ConnectionString}", connectionString);
logger.LogInformation("=".PadRight(60, '='));

try
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;

    // 1. 检查数据库连接
    logger.LogInformation("步骤 1/4: 检查数据库连接...");
    var canConnect = await SeedData.CheckDatabaseConnectionAsync(services);
    if (!canConnect)
    {
        throw new Exception("无法连接到数据库，请检查连接字符串配置");
    }
    logger.LogInformation("✓ 数据库连接正常");

    // 2. 重置数据库（仅开发环境且配置允许）
    if (app.Environment.IsDevelopment() && shouldResetDatabase)
    {
        logger.LogWarning("步骤 2/4: 重置数据库（开发环境）...");
        await SeedData.ResetDatabaseAsync(services);
        logger.LogInformation("✓ 数据库重置完成");
    }
    else
    {
        logger.LogInformation("步骤 2/4: 跳过数据库重置");
    }

    // 3. 初始化数据库和种子数据
    logger.LogInformation("步骤 3/4: 初始化数据库和种子数据...");
    await SeedData.InitializeAsync(services);
    logger.LogInformation("✓ 数据库初始化完成");

    // 4. 显示数据库统计信息
    logger.LogInformation("步骤 4/4: 获取数据库统计信息...");
    var stats = await SeedData.GetDatabaseStatisticsAsync(services);
    logger.LogInformation("✓ 数据库统计: {Statistics}", stats.ToString());

    logger.LogInformation("=".PadRight(60, '='));
    logger.LogInformation("数据库初始化完成，应用程序准备就绪");
    logger.LogInformation("=".PadRight(60, '='));

    // 显示默认账户信息
    if (app.Environment.IsDevelopment())
    {
        logger.LogInformation("");
        logger.LogInformation("默认测试账户信息:");
        logger.LogInformation("  管理员: admin / Admin123!");
        logger.LogInformation("  经  理: manager / Manager123!");
        logger.LogInformation("  用  户: user / User123!");
        logger.LogInformation("  访  客: guest / Guest123!");
        logger.LogInformation("");
    }
}
catch (Exception ex)
{
    logger.LogError("=".PadRight(60, '='));
    logger.LogError(ex, "初始化数据库时发生错误");
    logger.LogError("错误消息: {Message}", ex.Message);
    logger.LogError("堆栈跟踪: {StackTrace}", ex.StackTrace);
    logger.LogError("=".PadRight(60, '='));

    // 在开发环境显示详细错误
    if (app.Environment.IsDevelopment())
    {
        throw;
    }
    else
    {
        logger.LogCritical("应用程序将继续运行，但数据库可能未正确初始化");
    }
}

// 启动应用
logger.LogInformation("应用程序正在启动，监听地址: {Urls}", string.Join(", ", app.Urls));

app.Run();
