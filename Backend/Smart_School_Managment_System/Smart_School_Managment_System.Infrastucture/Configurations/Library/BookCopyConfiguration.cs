using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Library;

namespace Smart_School_Managment_System.Infrastucture.Configurations.Library
{
    public class BookCopyConfiguration : IEntityTypeConfiguration<BookCopy>
    {
        public void Configure(EntityTypeBuilder<BookCopy> builder)
        {
            builder.ToTable("BookCopies");

            // Unique Copy Number per Book
            builder.HasIndex(c => new { c.BookId, c.CopyNumber }).IsUnique();

            builder.Property(c => c.CopyNumber).IsRequired().HasMaxLength(50);
            builder.Property(c => c.Status).IsRequired().HasMaxLength(50).HasDefaultValue("Available");
            builder.Property(c => c.Condition).HasMaxLength(50);

            // Relationships
            builder.HasOne(c => c.Book)
                .WithMany(b => b.BookCopies)
                .HasForeignKey(c => c.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Loans)
                .WithOne(l => l.BookCopy)
                .HasForeignKey(l => l.BookCopyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
