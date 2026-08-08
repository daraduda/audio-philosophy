using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;
using Persistent.Managers;
using SoundSystem.Infrastructure.Admin;

namespace SoundSystem.BlazorAdmin.Auth;

/// <summary>
/// Custom Blazor Server auth state provider.
/// Reads the legacy manual cookie (set by MVC UsersController/Membership) at circuit
/// creation time (where HttpContext is still available) and caches the result for the
/// lifetime of the Blazor circuit.
/// </summary>
public class AdminAuthStateProvider : AuthenticationStateProvider
{
    private Task<AuthenticationState> _authStateTask;

    public AdminAuthStateProvider(IHttpContextAccessor httpContextAccessor)
    {
        // HttpContext is available during the initial HTTP request that creates the circuit.
        // We read the cookie once here and cache the resulting ClaimsPrincipal.
        _authStateTask = BuildAuthStateAsync(httpContextAccessor.HttpContext);
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
        => _authStateTask;

    /// <summary>Called from the Login page after the MVC controller sets the cookie and
    /// the user returns to the Blazor area. Refreshes the cached auth state.</summary>
    public void NotifyUserAuthenticated(string userId, string login)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, login),
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "AdminCookie"));
        _authStateTask = Task.FromResult(new AuthenticationState(principal));
        NotifyAuthenticationStateChanged(_authStateTask);
    }

    /// <summary>Called after logout so in-memory Blazor state is cleared.</summary>
    public void NotifyUserLoggedOut()
    {
        _authStateTask = Task.FromResult(Anonymous());
        NotifyAuthenticationStateChanged(_authStateTask);
    }

    private static Task<AuthenticationState> BuildAuthStateAsync(HttpContext? ctx)
    {
        if (ctx == null)
            return Task.FromResult(Anonymous());

        var cookieVal = ctx.Request.Cookies[AdminConstants.MembershipCookieName];
        if (string.IsNullOrEmpty(cookieVal) || !int.TryParse(cookieVal, out int userId))
            return Task.FromResult(Anonymous());

        // Validate the user still exists in the DB.
        var repo = new ManagerRepository();
        Model.Users? user;
        try { user = repo.UsersRepository.GetUser(userId); }
        catch { return Task.FromResult(Anonymous()); }

        if (user == null)
            return Task.FromResult(Anonymous());

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Login),
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "AdminCookie"));
        return Task.FromResult(new AuthenticationState(principal));
    }

    private static AuthenticationState Anonymous()
        => new(new ClaimsPrincipal(new ClaimsIdentity()));
}
