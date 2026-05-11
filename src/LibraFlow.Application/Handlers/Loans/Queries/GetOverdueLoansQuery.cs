using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.Loans.Queries;

public class GetOverdueLoansQuery : IRequest<PageResult<LoanResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    public class GetOverdueLoansQueryHandler : IRequestHandler<GetOverdueLoansQuery, PageResult<LoanResponse>>
    {
        private readonly ILoanRepository _loanRepository;

        public GetOverdueLoansQueryHandler(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<PageResult<LoanResponse>> Handle(GetOverdueLoansQuery request, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var query = _loanRepository.Query()
                .Include(l => l.Book)
                .Include(l => l.User)
                .Where(l => l.Status == LoanStatus.Active && l.DueDate < now);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderBy(l => l.DueDate)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            return new PageResult<LoanResponse>
            {
                Items = items.Select(l => new LoanResponse(l.Id, l.BookId, l.Book.Title,
                    l.UserId, $"{l.User.FirstName} {l.User.LastName}",
                    l.LoanDate, l.DueDate, l.ReturnDate, l.Status)).ToList(),
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
