using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Auths;
using LibraFlow.Persistence.Contexts;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class UserGroupRepository : EFEntityBaseRepository<UserGroup, LibraFlowDbContext>, IUserGroupRepository
{
    public UserGroupRepository(LibraFlowDbContext context) : base(context) { }
}
