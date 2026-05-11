using LibraFlow.Domain.Entities.Loans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraFlow.Persistence.Configurations;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("loans");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(l => l.BookId).HasColumnName("book_id");
        builder.Property(l => l.UserId).HasColumnName("user_id");
        builder.Property(l => l.LoanDate).HasColumnName("loan_date");
        builder.Property(l => l.DueDate).HasColumnName("due_date");
        builder.Property(l => l.ReturnDate).HasColumnName("return_date");
        builder.Property(l => l.Status).HasColumnName("status");

        builder.HasOne(l => l.Book)
            .WithMany(b => b.Loans)
            .HasForeignKey(l => l.BookId);

        builder.HasOne(l => l.User)
            .WithMany(u => u.Loans)
            .HasForeignKey(l => l.UserId);
    }
}
