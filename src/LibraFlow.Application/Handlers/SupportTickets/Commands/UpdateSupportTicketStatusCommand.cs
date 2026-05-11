using FluentValidation;
using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Enums;
using MediatR;
using OpenCrafter.Core.Exceptions;
using OpenCrafter.Core.Persistence;
using AppResources = LibraFlow.Application.Resources.Resources;

namespace LibraFlow.Application.Handlers.SupportTickets.Commands;

public class UpdateSupportTicketStatusCommand : IRequest
{
    public int Id { get; set; }
    public SupportTicketStatus Status { get; set; }
    public string? AdminResponse { get; set; }

    public class UpdateSupportTicketStatusCommandHandler : IRequestHandler<UpdateSupportTicketStatusCommand>
    {
        private readonly ISupportTicketRepository _ticketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateSupportTicketStatusCommandHandler(ISupportTicketRepository ticketRepository, IUnitOfWork unitOfWork)
        {
            _ticketRepository = ticketRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateSupportTicketStatusCommand request, CancellationToken cancellationToken)
        {
            var ticket = await _ticketRepository.GetByIdAsync(request.Id, cancellationToken);
            if (ticket == null)
                throw new RecordNotFoundException(AppResources.SupportTicketNotFoundMessage);

            ticket.Status = request.Status;
            ticket.AdminResponse = request.AdminResponse;
            ticket.UpdatedDate = DateTime.UtcNow;
            _ticketRepository.Update(ticket);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
