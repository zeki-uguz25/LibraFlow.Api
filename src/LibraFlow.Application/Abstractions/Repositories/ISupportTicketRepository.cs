using LibraFlow.Domain.Entities.SupportTickets;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Application.Abstractions.Repositories;

public interface ISupportTicketRepository : IReadBaseRepository<SupportTicket>, IWriteBaseRepository<SupportTicket>
{
}
