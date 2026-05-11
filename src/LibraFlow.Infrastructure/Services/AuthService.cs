using System.Security.Claims;
using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Application.Abstractions.Services;
using LibraFlow.Domain.Entities.Users;
using Microsoft.AspNetCore.Http;
using OpenCrafter.Core.Exceptions;

namespace LibraFlow.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUserRepository _userRepository;

    public AuthService(IHttpContextAccessor httpContextAccessor, IUserRepository userRepository)
    {
        _httpContextAccessor = httpContextAccessor;
        _userRepository = userRepository;
    }

    public int GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? _httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedException();

        return userId;
    }

    public async Task<User> GetCurrentUserAsync()
    {
        var userId = GetCurrentUserId();
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new UnauthorizedException();
        return user;
    }

    public void SetUserCookies(User user, string accessToken, string refreshToken)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null) return;

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        };

        context.Response.Cookies.Append("access_token", accessToken, cookieOptions);
        context.Response.Cookies.Append("refresh_token", refreshToken, cookieOptions);
    }

    public string GetCurrentUserIpAddress()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null) return string.Empty;

        var forwarded = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwarded))
            return forwarded.Split(',')[0].Trim();

        return context.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
    }

    public string GetCurrentUserUserAgent()
        => _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault() ?? string.Empty;

    public void ClearUserCookies()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null) return;

        context.Response.Cookies.Delete("access_token");
        context.Response.Cookies.Delete("refresh_token");
    }

    public bool HasPermission(string permission)
    {
        var permissions = _httpContextAccessor.HttpContext?.User.Claims
            .Where(c => c.Type == "permission")
            .Select(c => c.Value)
            .ToHashSet() ?? new HashSet<string>();

        return permissions.Contains(permission);
    }
}
