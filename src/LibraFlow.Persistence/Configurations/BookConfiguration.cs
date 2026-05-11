using LibraFlow.Domain.Entities.Books;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraFlow.Persistence.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("books");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(b => b.Title).HasColumnName("title").HasMaxLength(500).IsRequired();
        builder.Property(b => b.ISBN).HasColumnName("isbn").HasMaxLength(20).IsRequired();
        builder.Property(b => b.AuthorId).HasColumnName("author_id");
        builder.Property(b => b.CategoryId).HasColumnName("category_id");
        builder.Property(b => b.PublishYear).HasColumnName("publish_year");
        builder.Property(b => b.TotalCopies).HasColumnName("total_copies");
        builder.Property(b => b.AvailableCopies).HasColumnName("available_copies");
        builder.Property(b => b.IsActive).HasColumnName("is_active");
        builder.Property(b => b.CreatedDate).HasColumnName("created_date");
        builder.Property(b => b.IsDeleted).HasColumnName("is_deleted");
        builder.Property(b => b.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId);

        builder.HasOne(b => b.Category)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId);

        builder.HasQueryFilter(b => !b.IsDeleted);
    }
}
