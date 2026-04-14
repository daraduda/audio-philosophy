using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Components.Authorization;
using Persistent;
using Persistent.Contenxt;
using SoundSystem.Controllers;
using SoundSystem.Infrastructure;
using SoundSystem.BlazorAdmin.Auth;
using BizicoSoft.Solution.Web.Cookie;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // preserve PascalCase to match JS widget expectations
    });
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

// Add Entity Framework
builder.Services.AddDbContext<SoundSystemDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Blazor Server support for the admin area
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AdminAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<AdminAuthStateProvider>());

// Add session support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add authentication
builder.Services.AddAuthentication("CookieAuthentication")
    .AddCookie("CookieAuthentication", options =>
    {
        options.LoginPath = "/blazor-admin/login";
        options.LogoutPath = "/blazor-admin/logoff";
        options.AccessDeniedPath = "/blazor-admin/login";
    });

// Add logging
builder.Services.AddLogging();

var app = builder.Build();

// Configure static service locators
var serviceProvider = app.Services;
ServiceLocator.Configure(
    serviceProvider.GetRequiredService<IHttpContextAccessor>(),
    serviceProvider.GetRequiredService<IWebHostEnvironment>(),
    serviceProvider.GetRequiredService<IMemoryCache>(),
    serviceProvider.GetRequiredService<IConfiguration>());
CookieProvider.Configure(serviceProvider.GetRequiredService<IHttpContextAccessor>());
Persistent.Managers.ManagerRepository.ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Serve project-level static folders (pre-.NET Core layout)
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(app.Environment.ContentRootPath, "Content")),
    RequestPath = "/Content"
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(app.Environment.ContentRootPath, "Scripts")),
    RequestPath = "/Scripts"
});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(app.Environment.ContentRootPath, "fonts")),
    RequestPath = "/fonts"
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(app.Environment.ContentRootPath, "Areas", "Admin", "Content")),
    RequestPath = "/Areas/Admin/Content"
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.UseSession();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "ap-categories",
    pattern: "products/{id}/{slug?}",
    defaults: new { controller = "Items", action = "List" });

app.MapControllerRoute(
    name: "ap-products",
    pattern: "product/{id}/{slug?}",
    defaults: new { controller = "Items", action = "Views" });

app.MapControllerRoute(
    name: "ap-category",
    pattern: "products",
    defaults: new { controller = "Category", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();

// Blazor Server for the new admin area – must come after MVC routes
app.MapRazorComponents<SoundSystem.BlazorAdmin.App>()
    .AddInteractiveServerRenderMode();

app.Run();
