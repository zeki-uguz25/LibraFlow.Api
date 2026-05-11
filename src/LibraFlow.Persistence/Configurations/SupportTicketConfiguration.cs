using LibraFlow.Domain.Entities.SupportTickets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraFlow.Persistence.Configurations;

public class SupportTicketConfiguration : IEntityTypeConfiguration<SupportTicket>
{
    public void Configure(EntityTypeBuilder<SupportTicket> builder)
    {
        builder.ToTable("support_tickets");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(s => s.UserId).HasColumnName("user_id");
        builder.Property(s => s.Subject).HasColumnName("subject").HasMaxLength(500);
        builder.Property(s => s.Message).HasColumnName("message");
        builder.Property(s => s.Status).HasColumnName("status");
        builder.Property(s => s.AdminResponse).HasColumnName("admin_response");
        builder.Property(s => s.CreatedDate).HasColumnName("created_date");
        builder.Property(s => s.UpdatedDate).HasColumnName("updated_date");

        builder.HasOne(s => s.User)
            .WithMany(u => u.SupportTickets)
            .HasForeignKey(s => s.UserId);
    }
}
