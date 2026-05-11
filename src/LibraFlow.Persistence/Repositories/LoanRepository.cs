using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.Loans;
using LibraFlow.Persistence.Contexts;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class LoanRepository : EFEntityBaseRepository<Loan, LibraFlowDbContext>, ILoanRepository
{
    public LoanRepository(LibraFlowDbContext context) : base(context) { }
}
