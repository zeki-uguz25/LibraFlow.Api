using LibraFlow.Domain.Entities.Loans;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Abstractions.Repositories;

public interface ILoanRepository : IReadBaseRepository<Loan>, IWriteBaseRepository<Loan>
{
}
