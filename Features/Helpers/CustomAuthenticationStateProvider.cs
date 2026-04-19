using System.Security.Claims;
using DocumentManagementSystem.Features.Data.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace DocumentManagementSystem.Features.Helpers;

public sealed class CustomAuthenticationStateProvider(
    ProtectedSessionStorage sessionStorage,
    IHttpContextAccessor httpContextAccessor) : AuthenticationStateProvider
{
    private const string SessionKey = "document-management-auth";
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var principal = await GetCurrentPrincipalAsync();
        return new AuthenticationState(principal);
    }

    public async Task SignInAsync(User user)
    {
        var session = new AuthenticatedUserSession
        {
            UserId = user.Id,
            Username = user.Username,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role.ToString()
        };

        await sessionStorage.SetAsync(SessionKey, session);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(CreatePrincipal(session))));
    }

    public async Task SignOutAsync()
    {
        await sessionStorage.DeleteAsync(SessionKey);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(Anonymous)));
    }

    public async Task<AuthenticatedUserSession?> GetCurrentUserSessionAsync()
    {
        var httpContextSession = CreateSessionFromHttpContext();
        if (httpContextAccessor.HttpContext is not null)
        {
            return httpContextSession;
        }

        try
        {
            var storedSession = await sessionStorage.GetAsync<AuthenticatedUserSession>(SessionKey);
            if (storedSession.Success && storedSession.Value is not null)
            {
                return storedSession.Value;
            }
        }
        catch
        {
        }

        return null;
    }

    private async Task<ClaimsPrincipal> GetCurrentPrincipalAsync()
    {
        var session = await GetCurrentUserSessionAsync();
        return session is null ? Anonymous : CreatePrincipal(session);
    }

    private static ClaimsPrincipal CreatePrincipal(AuthenticatedUserSession session)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, session.UserId.ToString()),
            new(ClaimTypes.Name, session.Username),
            new(ClaimTypes.GivenName, session.FirstName),
            new(ClaimTypes.Surname, session.LastName),
            new(ClaimTypes.Role, session.Role)
        };

        return new ClaimsPrincipal(new ClaimsIdentity(claims, nameof(CustomAuthenticationStateProvider)));
    }

    private AuthenticatedUserSession? CreateSessionFromHttpContext()
    {
        var httpContext = httpContextAccessor.HttpContext;
        var session = httpContext?.Session;
        if (session is not null &&
            int.TryParse(session.GetString(AuthSessionKeys.UserId), out var sessionUserId))
        {
            return new AuthenticatedUserSession
            {
                UserId = sessionUserId,
                Username = session.GetString(AuthSessionKeys.Username) ?? string.Empty,
                FirstName = session.GetString(AuthSessionKeys.FirstName) ?? string.Empty,
                LastName = session.GetString(AuthSessionKeys.LastName) ?? string.Empty,
                Role = session.GetString(AuthSessionKeys.Role) ?? string.Empty
            };
        }

        var user = httpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
        {
            return null;
        }

        return new AuthenticatedUserSession
        {
            UserId = userId,
            Username = user.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty,
            FirstName = user.FindFirst(ClaimTypes.GivenName)?.Value ?? string.Empty,
            LastName = user.FindFirst(ClaimTypes.Surname)?.Value ?? string.Empty,
            Role = user.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty
        };
    }
}
