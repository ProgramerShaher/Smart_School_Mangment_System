using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Library;

namespace Smart_School_Managment_System.Infrastucture.Configurations.Library
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");

            builder.HasIndex(b => b.ISBN).IsUnique().HasFilter("[ISBN] IS NOT NULL");
            builder.HasIndex(b => b.Title);
            builder.HasIndex(b => b.Category);

            builder.Property(b => b.Title).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Author).IsRequired().HasMaxLength(100);
            builder.Property(b => b.ISBN).HasMaxLength(20);
            builder.Property(b => b.Publisher).HasMaxLength(100);
            builder.Property(b => b.Category).HasMaxLength(100);
            builder.Property(b => b.Description).HasMaxLength(1000);

            // Relationships
            builder.HasMany(b => b.BookCopies)
                .WithOne(c => c.Book)
                .HasForeignKey(c => c.BookId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent accidental deletion of books with copies
        }
    }
}
