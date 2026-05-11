using LibraFlow.Domain.Entities.Auths;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Abstractions.Repositories;

public interface IGroupRepository : IReadBaseRepository<Group>, IWriteBaseRepository<Group>
{
    Task<Group?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
}
