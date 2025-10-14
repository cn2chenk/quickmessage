using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuickMessage.Infrastructure.Database;
using QuickMessage.Modules.Identity.Data;
using QuickMessage.Modules.Identity.Extensions;

var builder = WebApplication.CreateBuilder(args);

// 获取连接字符串
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 1. 注册主数据库上下文（统一管理所有模块）
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. 注册身份认证模块（使用全局上下文）
builder.Services.AddIdentityModule<ApplicationDbContext>(builder.Configuration);

// 3. 手动注册 IdentityDbContext 作为模块上下文（供 ApplicationDbContext 发现）
builder.Services.AddScoped<IModuleDbContext>(provider =>
{
    var options = new DbContextOptionsBuilder<IdentityDbContext>()
        .UseSqlite(connectionString)
        .Options;
    return new IdentityDbContext(options);
});


builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
