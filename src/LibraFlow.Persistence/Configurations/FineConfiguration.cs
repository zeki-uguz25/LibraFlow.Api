using LibraFlow.Domain.Entities.Fines;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraFlow.Persistence.Configurations;

public class FineConfiguration : IEntityTypeConfiguration<Fine>
{
    public void Configure(EntityTypeBuilder<Fine> builder)
    {
        builder.ToTable("fines");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(f => f.LoanId).HasColumnName("loan_id");
        builder.Property(f => f.UserId).HasColumnName("user_id");
        builder.Property(f => f.Amount).HasColumnName("amount").HasColumnType("decimal(10,2)");
        builder.Property(f => f.Status).HasColumnName("status");
        builder.Property(f => f.PaidDate).HasColumnName("paid_date");
        builder.Property(f => f.CreatedDate).HasColumnName("created_date");

        builder.HasOne(f => f.Loan)
            .WithOne(l => l.Fine)
            .HasForeignKey<Fine>(f => f.LoanId);

        builder.HasOne(f => f.User)
            .WithMany(u => u.Fines)
            .HasForeignKey(f => f.UserId);
    }
}
