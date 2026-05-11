using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Authors;
using LibraFlow.Persistence.Contexts;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class AuthorRepository : EFEntityBaseRepository<Author, LibraFlowDbContext>, IAuthorRepository
{
    public AuthorRepository(LibraFlowDbContext context) : base(context) { }
}
