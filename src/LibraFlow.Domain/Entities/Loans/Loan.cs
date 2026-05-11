using LibraFlow.Domain.Entities.Books;
using LibraFlow.Domain.Entities.Fines;
using LibraFlow.Domain.Entities.Users;
using LibraFlow.Domain.Enums;

namespace LibraFlow.Domain.Entities.Loans;

public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int UserId { get; set; }
    public DateTime LoanDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Active;

    public Book Book { get; set; } = null!;
    public User User { get; set; } = null!;
    public Fine? Fine { get; set; }
}
