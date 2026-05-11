using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Categories;
using LibraFlow.Persistence.Contexts;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class CategoryRepository : EFEntityBaseRepository<Category, LibraFlowDbContext>, ICategoryRepository
{
    public CategoryRepository(LibraFlowDbContext context) : base(context) { }
}
