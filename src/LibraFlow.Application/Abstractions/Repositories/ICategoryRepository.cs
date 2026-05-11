using LibraFlow.Domain.Entities.Categories;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Abstractions.Repositories;

public interface ICategoryRepository : IReadBaseRepository<Category>, IWriteBaseRepository<Category>
{
}
