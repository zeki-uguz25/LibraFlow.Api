using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Fines;
using LibraFlow.Persistence.Contexts;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class FineRepository : EFEntityBaseRepository<Fine, LibraFlowDbContext>, IFineRepository
{
    public FineRepository(LibraFlowDbContext context) : base(context) { }
}
