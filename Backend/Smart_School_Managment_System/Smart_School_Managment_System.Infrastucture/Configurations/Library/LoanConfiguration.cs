using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Library;

namespace Smart_School_Managment_System.Infrastucture.Configurations.Library
{
    public class LoanConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.ToTable("Loans");

            //builder.Property(l => l.Status).IsRequired().HasMaxLength(50).HasDefaultValue("Active");
            //builder.Property(l => l.Remarks).HasMaxLength(500);
            //builder.Property(l => l.Fine).HasColumnType("decimal(18,2)");

            // Relationships
            builder.HasOne(l => l.BookCopy)
                .WithMany(c => c.Loans)
                .HasForeignKey(l => l.BookCopyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(l => l.Student)
                .WithMany(s => s.Loans)
                .HasForeignKey(l => l.StudentId)
                .OnDelete(DeleteBehavior.Restrict); // Critical: Restrict to prevent cycles with PersonBase
        }
    }
}
