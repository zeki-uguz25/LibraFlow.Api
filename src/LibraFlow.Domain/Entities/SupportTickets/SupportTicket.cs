using LibraFlow.Domain.Entities.Users;
using LibraFlow.Domain.Enums;

namespace LibraFlow.Domain.Entities.SupportTickets;

public class SupportTicket
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public SupportTicketStatus Status { get; set; } = SupportTicketStatus.Open;
    public string? AdminResponse { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }

    public User User { get; set; } = null!;
}
