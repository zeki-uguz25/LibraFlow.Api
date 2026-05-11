using LibraFlow.Domain.Entities.Authors;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Abstractions.Repositories;

public interface IAuthorRepository : IReadBaseRepository<Author>, IWriteBaseRepository<Author>
{
}
