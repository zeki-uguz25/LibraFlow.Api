using LibraFlow.Domain.Entities.Users;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Abstractions.Repositories;

public interface IUserRepository : IReadBaseRepository<User>, IWriteBaseRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetWithGroupsAsync(int userId, CancellationToken cancellationToken = default);
}
