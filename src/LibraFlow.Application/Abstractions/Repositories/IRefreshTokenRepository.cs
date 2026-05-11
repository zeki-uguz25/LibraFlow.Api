using LibraFlow.Domain.Entities.Auths;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Abstractions.Repositories;

public interface IRefreshTokenRepository : IReadBaseRepository<RefreshToken>, IWriteBaseRepository<RefreshToken>
{
    Task<RefreshToken?> GetActiveTokenAsync(string token, CancellationToken cancellationToken = default);
}
