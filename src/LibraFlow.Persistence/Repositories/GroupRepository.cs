using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Auths;
using LibraFlow.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class GroupRepository : EFEntityBaseRepository<Group, LibraFlowDbContext>, IGroupRepository
{
    public GroupRepository(LibraFlowDbContext context) : base(context) { }

    public async Task<Group?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        => await DbSet.FirstOrDefaultAsync(g => g.Code == code, cancellationToken);
}
