using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Auths;
using LibraFlow.Persistence.Contexts;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class GroupPermissionRepository : EFEntityBaseRepository<GroupPermission, LibraFlowDbContext>, IGroupPermissionRepository
{
    public GroupPermissionRepository(LibraFlowDbContext context) : base(context) { }
}
