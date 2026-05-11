using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Users;
using LibraFlow.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class UserRepository : EFEntityBaseRepository<User, LibraFlowDbContext>, IUserRepository
{
    public UserRepository(LibraFlowDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await DbSet.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public async Task<User?> GetWithGroupsAsync(int userId, CancellationToken cancellationToken = default)
        => await DbSet
            .Include(u => u.UserGroups)
                .ThenInclude(ug => ug.Group)
                    .ThenInclude(g => g.GroupPermissions)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
}
