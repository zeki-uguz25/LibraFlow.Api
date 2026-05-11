using LibraFlow.Domain.Entities.Books;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Abstractions.Repositories;

public interface IBookRepository : IReadBaseRepository<Book>, IWriteBaseRepository<Book>
{
}
