using LibraFlow.Domain.Entities.Auths;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraFlow.Persistence.Configurations;

public class UserLoginLogConfiguration : IEntityTypeConfiguration<UserLoginLog>
{
    public void Configure(EntityTypeBuilder<UserLoginLog> builder)
    {
        builder.ToTable("user_login_logs");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(l => l.UserId).HasColumnName("user_id");
        builder.Property(l => l.Email).HasColumnName("email").HasMaxLength(256).IsRequired();
        builder.Property(l => l.IsSuccess).HasColumnName("is_success");
        builder.Property(l => l.FailureReason).HasColumnName("failure_reason");
        builder.Property(l => l.IpAddress).HasColumnName("ip_address").HasMaxLength(50);
        builder.Property(l => l.UserAgent).HasColumnName("user_agent");
        builder.Property(l => l.LoginAtUtc).HasColumnName("login_at_utc");

        builder.HasOne(l => l.User)
            .WithMany(u => u.LoginLogs)
            .HasForeignKey(l => l.UserId)
            .IsRequired(false);
    }
}
