using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.Loans.Queries;

public class GetListLoanQuery : IRequest<PageResult<LoanResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int? UserId { get; set; }
    public LoanStatus? Status { get; set; }

    public class GetListLoanQueryHandler : IRequestHandler<GetListLoanQuery, PageResult<LoanResponse>>
    {
        private readonly ILoanRepository _loanRepository;

        public GetListLoanQueryHandler(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<PageResult<LoanResponse>> Handle(GetListLoanQuery request, CancellationToken cancellationToken)
        {
            var query = _loanRepository.Query()
                .Include(l => l.Book)
                .Include(l => l.User)
                .AsQueryable();

            if (request.UserId.HasValue)
                query = query.Where(l => l.UserId == request.UserId.Value);

            if (request.Status.HasValue)
                query = query.Where(l => l.Status == request.Status.Value);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(l => l.LoanDate)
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
