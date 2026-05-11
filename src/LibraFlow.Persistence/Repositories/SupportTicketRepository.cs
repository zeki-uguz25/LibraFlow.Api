using LibraFlow.Application.Abstractions.Repositories;
using LibraFlow.Domain.Entities.SupportTickets;
using LibraFlow.Persistence.Contexts;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Repositories;

public class SupportTicketRepository : EFEntityBaseRepository<SupportTicket, LibraFlowDbContext>, ISupportTicketRepository
{
    public SupportTicketRepository(LibraFlowDbContext context) : base(context) { }
}
