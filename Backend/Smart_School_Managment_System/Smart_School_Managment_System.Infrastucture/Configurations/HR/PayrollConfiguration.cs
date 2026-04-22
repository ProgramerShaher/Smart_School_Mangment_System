using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.HR;

namespace Smart_School_Managment_System.Infrastucture.Configurations.HR
{
    public class PayrollConfiguration : IEntityTypeConfiguration<Payroll>
    {
        public void Configure(EntityTypeBuilder<Payroll> builder)
        {
            builder.ToTable("Payrolls");

            builder.Property(p => p.GrossSalary)
                .HasPrecision(18, 2);

            builder.Property(p => p.Deductions)
                .HasPrecision(18, 2);

            builder.Property(p => p.NetSalary)
                .HasPrecision(18, 2);

            builder.Property(p => p.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.PaymentMethod)
                .HasMaxLength(50);

            // Unique Index - one payroll per employee per month
            builder.HasIndex(p => new { p.EmployeeId, p.Month, p.Year })
                .IsUnique();

            // Relationship
            builder.HasOne(p => p.Employee)
                .WithMany(e => e.Payrolls)
                .HasForeignKey(p => p.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
