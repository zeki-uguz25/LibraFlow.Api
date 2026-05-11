using LibraFlow.Domain.Entities.Authors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraFlow.Persistence.Configurations;

public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.ToTable("authors");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(a => a.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
        builder.Property(a => a.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();
        builder.Property(a => a.Bio).HasColumnName("bio");
        builder.Property(a => a.IsActive).HasColumnName("is_active");
    }
}
