using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.Fines.Queries;

public class GetListFineQuery : IRequest<PageResult<FineResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int? UserId { get; set; }
    public FineStatus? Status { get; set; }

    public class GetListFineQueryHandler : IRequestHandler<GetListFineQuery, PageResult<FineResponse>>
    {
        private readonly IFineRepository _fineRepository;

        public GetListFineQueryHandler(IFineRepository fineRepository)
        {
            _fineRepository = fineRepository;
        }

        public async Task<PageResult<FineResponse>> Handle(GetListFineQuery request, CancellationToken cancellationToken)
        {
            var query = _fineRepository.Query()
                .Include(f => f.Loan).ThenInclude(l => l.Book)
                .Include(f => f.User)
                .AsQueryable();

            if (request.UserId.HasValue)
                query = query.Where(f => f.UserId == request.UserId.Value);

            if (request.Status.HasValue)
                query = query.Where(f => f.Status == request.Status.Value);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(f => f.CreatedDate)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            return new PageResult<FineResponse>
            {
                Items = items.Select(f => new FineResponse(f.Id, f.LoanId, f.UserId,
                    $"{f.User.FirstName} {f.User.LastName}",
                    f.Loan.Book.Title, f.Amount, f.Status, f.PaidDate, f.CreatedDate)).ToList(),
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
