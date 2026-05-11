using LibraFlow.Domain.Entities.Users;

namespace LibraFlow.Application.Abstractions.Services;

public interface IAuthService
{
    int GetCurrentUserId();
    Task<User> GetCurrentUserAsync();
    void SetUserCookies(User user, string accessToken, string refreshToken);
    string GetCurrentUserIpAddress();
    string GetCurrentUserUserAgent();
    void ClearUserCookies();
    bool HasPermission(string permission);
}
