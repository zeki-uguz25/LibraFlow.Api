using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenCrafter.Core.Exceptions;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.SupportTickets.Queries;

public class GetSupportTicketQuery : IRequest<SupportTicketResponse>
{
    public int Id { get; set; }

    public class GetSupportTicketQueryHandler : IRequestHandler<GetSupportTicketQuery, SupportTicketResponse>
    {
        private readonly ISupportTicketRepository _ticketRepository;

        public GetSupportTicketQueryHandler(ISupportTicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<SupportTicketResponse> Handle(GetSupportTicketQuery request, CancellationToken cancellationToken)
        {
            var ticket = await _ticketRepository.Query()
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (ticket == null)
                throw new RecordNotFoundException(AppResources.SupportTicketNotFoundMessage);

            return new SupportTicketResponse(ticket.Id, ticket.UserId,
                $"{ticket.User.FirstName} {ticket.User.LastName}",
                ticket.Subject, ticket.Message, ticket.Status,
                ticket.AdminResponse, ticket.CreatedDate, ticket.UpdatedDate);
        }
    }
}

public record SupportTicketResponse(int Id, int UserId, string UserName,
    string Subject, string Message, SupportTicketStatus Status,
    string? AdminResponse, DateTime CreatedDate, DateTime? UpdatedDate);
