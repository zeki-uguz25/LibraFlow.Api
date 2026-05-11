namespace LibraFlow.Application.Abstractions.Services;

public interface ITokenService
{
    string GenerateAccessToken(int userId, string email, IEnumerable<string> permissions);
    string GenerateRefreshToken();
    DateTime GetRefreshTokenExpiry();
}
