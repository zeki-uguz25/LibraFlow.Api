using LibraFlow.Domain.Entities.Auths;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraFlow.Persistence.Configurations;

public class GroupPermissionConfiguration : IEntityTypeConfiguration<GroupPermission>
{
    public void Configure(EntityTypeBuilder<GroupPermission> builder)
    {
        builder.ToTable("group_permissions");
        builder.HasKey(gp => gp.Id);
        builder.Property(gp => gp.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(gp => gp.GroupId).HasColumnName("group_id");
        builder.Property(gp => gp.PermissionCode).HasColumnName("permission_code").HasMaxLength(100).IsRequired();

        builder.HasOne(gp => gp.Group)
            .WithMany(g => g.GroupPermissions)
            .HasForeignKey(gp => gp.GroupId);
    }
}
