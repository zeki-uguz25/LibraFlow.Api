using LibraFlow.Domain.Entities.Authors;
using LibraFlow.Domain.Entities.Categories;
using LibraFlow.Domain.Entities.Loans;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Domain.Entities.Books;

public class Book : ISoftDeletable
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
    public int PublishYear { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Author Author { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
