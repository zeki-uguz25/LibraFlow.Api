using LibraFlow.Domain.Entities.Auths;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Abstractions.Repositories;

public interface IUserGroupRepository : IReadBaseRepository<UserGroup>, IWriteBaseRepository<UserGroup>
{
}
