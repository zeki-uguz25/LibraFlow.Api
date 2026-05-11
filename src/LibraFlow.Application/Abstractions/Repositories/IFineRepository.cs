using LibraFlow.Domain.Entities.Fines;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Abstractions.Repositories;

public interface IFineRepository : IReadBaseRepository<Fine>, IWriteBaseRepository<Fine>
{
}
