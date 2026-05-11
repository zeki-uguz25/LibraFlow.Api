using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Books;
using LibraFlow.Persistence.Contexts;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class BookRepository : EFEntityBaseRepository<Book, LibraFlowDbContext>, IBookRepository
{
    public BookRepository(LibraFlowDbContext context) : base(context) { }
}
