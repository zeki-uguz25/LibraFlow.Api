using LibraFlow.Domain.Entities.Loans;
using LibraFlow.Domain.Entities.Users;
using LibraFlow.Domain.Enums;

namespace LibraFlow.Domain.Entities.Fines;

public class Fine
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public FineStatus Status { get; set; } = FineStatus.Pending;
    public DateTime? PaidDate { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public Loan Loan { get; set; } = null!;
    public User User { get; set; } = null!;
}
