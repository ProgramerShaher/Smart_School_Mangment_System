using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Fees;

namespace Smart_School_Managment_System.Infrastructure.Configurations
{
    /// <summary>
    /// إعدادات كيان StudentFee باستخدام Fluent API
    /// </summary>
    public class StudentFeeConfiguration : IEntityTypeConfiguration<StudentFee>
    {
        public void Configure(EntityTypeBuilder<StudentFee> builder)
        {
            // Indexes for performance
            builder.HasIndex(sf => new { sf.StudentId, sf.IsPaid });
            builder.HasIndex(sf => new { sf.StudentId, sf.AcademicYearId });
            builder.HasIndex(sf => sf.DueDate);

            // Decimal precision
            builder.Property(sf => sf.Amount).HasPrecision(18, 2);
            builder.Property(sf => sf.Discount).HasPrecision(18, 2);
            builder.Property(sf => sf.NetAmount).HasPrecision(18, 2);
            builder.Property(sf => sf.PaidAmount).HasPrecision(18, 2);
            builder.Property(sf => sf.RemainingAmount).HasPrecision(18, 2);

            // Relationships
            builder.HasOne(sf => sf.Student)
                .WithMany(s => s.StudentFees)
                .HasForeignKey(sf => sf.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sf => sf.FeeType)
                .WithMany(ft => ft.StudentFees)
                .HasForeignKey(sf => sf.FeeTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sf => sf.AcademicYear)
                .WithMany(ay => ay.StudentFees)
                .HasForeignKey(sf => sf.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(sf => sf.Payments)
                .WithOne(p => p.StudentFee)
                .HasForeignKey(p => p.StudentFeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
