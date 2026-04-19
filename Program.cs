using DocumentManagementSystem.Features.Data;
using DocumentManagementSystem.Features.Data.Enums;
using DocumentManagementSystem.Features.Helpers;
using DocumentManagementSystem.Features.Repositories.Implementations;
using DocumentManagementSystem.Features.Repositories.Interfaces;
using DocumentManagementSystem.Features.Services.Implementations;
using DocumentManagementSystem.Features.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "DocumentManagementSystem.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(8);
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
        options.Cookie.Name = "DocumentManagementSystem.Auth";
    });
builder.Services.AddAuthorization();
builder.Services.AddMudServices();
builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddScoped(sp => (CustomAuthenticationStateProvider)sp.GetRequiredService<AuthenticationStateProvider>());

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "server=localhost;port=3306;database=document_management_system;user=root;password=;";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapPost("/auth/login", async (
    [FromForm] LoginFormRequest request,
    IUserService userService,
    HttpContext httpContext) =>
{
    var user = await userService.AuthenticateAsync(request.Username, request.Password);
    if (user is null)
    {
        var failedReturnUrl = string.IsNullOrWhiteSpace(request.ReturnUrl) ? "/" : request.ReturnUrl;
        return Results.LocalRedirect($"/login?error=1&returnUrl={Uri.EscapeDataString(failedReturnUrl)}");
    }

    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Name, user.Username),
        new(ClaimTypes.GivenName, user.FirstName),
        new(ClaimTypes.Surname, user.LastName),
        new(ClaimTypes.Role, user.Role.ToString())
    };

    var principal = new ClaimsPrincipal(
        new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

    await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

    httpContext.Session.SetString(AuthSessionKeys.UserId, user.Id.ToString());
    httpContext.Session.SetString(AuthSessionKeys.Username, user.Username);
    httpContext.Session.SetString(AuthSessionKeys.FirstName, user.FirstName);
    httpContext.Session.SetString(AuthSessionKeys.LastName, user.LastName);
    httpContext.Session.SetString(AuthSessionKeys.Role, user.Role.ToString());

    var targetUrl = ResolvePostLoginUrl(request.ReturnUrl, user.Role);
    var welcomeTarget = QueryHelpers.AddQueryString(targetUrl, "welcome", user.FirstName);
    return Results.LocalRedirect(welcomeTarget);
}).AllowAnonymous().DisableAntiforgery();

app.MapGet("/auth/logout", async (HttpContext httpContext) =>
{
    await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    httpContext.Session.Clear();
    return Results.LocalRedirect("/login");
}).AllowAnonymous();

app.MapRazorComponents<DocumentManagementSystem.Components.App>()
    .AddInteractiveServerRenderMode();


app.Run();

static string ResolvePostLoginUrl(string? returnUrl, UserRole role)
{
    if (!string.IsNullOrWhiteSpace(returnUrl))
    {
        return returnUrl;
    }

    return role switch
    {
        UserRole.Admin => "/users",
        UserRole.Staff => "/documents",
        _ => "/"
    };
}
