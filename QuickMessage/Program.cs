using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuickMessage.Infrastructure.Database;
using QuickMessage.Modules.Identity.Data;
using QuickMessage.Modules.Identity.Extensions;

var builder = WebApplication.CreateBuilder(args);

// 获取连接字符串
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 1. 注册主数据库上下文（继承自 IdentityDbContext）
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. 注册 Identity 模块（使用 ApplicationDbContext）
builder.Services.AddIdentityModule<ApplicationDbContext>(builder.Configuration);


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
