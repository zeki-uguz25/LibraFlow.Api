using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Auths;
using LibraFlow.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class RefreshTokenRepository : EFEntityBaseRepository<RefreshToken, LibraFlowDbContext>, IRefreshTokenRepository
{
    public RefreshTokenRepository(LibraFlowDbContext context) : base(context) { }

    public async Task<RefreshToken?> GetActiveTokenAsync(string token, CancellationToken cancellationToken = default)
        => await DbSet.FirstOrDefaultAsync(
            rt => rt.Token == token && rt.RevokedAt == null && rt.ExpiresAt > DateTime.UtcNow,
            cancellationToken);
}
