using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.SupportTickets.Queries;

public class GetListSupportTicketQuery : IRequest<PageResult<SupportTicketResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int? UserId { get; set; }
    public SupportTicketStatus? Status { get; set; }

    public class GetListSupportTicketQueryHandler : IRequestHandler<GetListSupportTicketQuery, PageResult<SupportTicketResponse>>
    {
        private readonly ISupportTicketRepository _ticketRepository;

        public GetListSupportTicketQueryHandler(ISupportTicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<PageResult<SupportTicketResponse>> Handle(GetListSupportTicketQuery request, CancellationToken cancellationToken)
        {
            var query = _ticketRepository.Query()
                .Include(t => t.User)
                .AsQueryable();

            if (request.UserId.HasValue)
                query = query.Where(t => t.UserId == request.UserId.Value);

            if (request.Status.HasValue)
                query = query.Where(t => t.Status == request.Status.Value);

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .OrderByDescending(t => t.CreatedDate)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            return new PageResult<SupportTicketResponse>
            {
                Items = items.Select(t => new SupportTicketResponse(t.Id, t.UserId,
                    $"{t.User.FirstName} {t.User.LastName}",
                    t.Subject, t.Message, t.Status,
                    t.AdminResponse, t.CreatedDate, t.UpdatedDate)).ToList(),
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
