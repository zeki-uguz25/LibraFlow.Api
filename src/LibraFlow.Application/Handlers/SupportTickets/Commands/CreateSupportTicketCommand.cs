using FluentValidation;
using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.SupportTickets;
using MediatR;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Handlers.SupportTickets.Commands;

public class CreateSupportTicketCommand : IRequest<CreateSupportTicketResponse>
{
    public int UserId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    public class CreateSupportTicketCommandValidator : AbstractValidator<CreateSupportTicketCommand>
    {
        public CreateSupportTicketCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.Subject).NotEmpty().MaximumLength(500);
            RuleFor(x => x.Message).NotEmpty();
        }
    }

    public class CreateSupportTicketCommandHandler : IRequestHandler<CreateSupportTicketCommand, CreateSupportTicketResponse>
    {
        private readonly ISupportTicketRepository _ticketRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateSupportTicketCommandHandler(ISupportTicketRepository ticketRepository, IUnitOfWork unitOfWork)
        {
            _ticketRepository = ticketRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateSupportTicketResponse> Handle(CreateSupportTicketCommand request, CancellationToken cancellationToken)
        {
            var ticket = new SupportTicket
            {
                UserId = request.UserId,
                Subject = request.Subject,
                Message = request.Message,
                CreatedDate = DateTime.UtcNow
            };

            await _ticketRepository.AddAsync(ticket, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new CreateSupportTicketResponse(ticket.Id);
        }
    }
}

public record CreateSupportTicketResponse(int Id);
