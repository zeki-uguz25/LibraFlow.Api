using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenCrafter.Core.Persistence;

namespace LibraFlow.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_logs");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(a => a.TableName).HasColumnName("table_name").HasMaxLength(100).IsRequired();
        builder.Property(a => a.Action).HasColumnName("action").HasMaxLength(20).IsRequired();
        builder.Property(a => a.KeyValues).HasColumnName("key_values");
        builder.Property(a => a.OldValues).HasColumnName("old_values");
        builder.Property(a => a.NewValues).HasColumnName("new_values");
        builder.Property(a => a.UserId).HasColumnName("user_id");
        builder.Property(a => a.ChangedAt).HasColumnName("changed_at");
    }
}
