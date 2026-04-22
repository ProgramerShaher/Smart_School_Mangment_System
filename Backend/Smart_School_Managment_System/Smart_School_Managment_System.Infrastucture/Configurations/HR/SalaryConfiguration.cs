using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.HR;

namespace Smart_School_Managment_System.Infrastucture.Configurations.HR
{
    public class SalaryConfiguration : IEntityTypeConfiguration<Salary>
    {
        public void Configure(EntityTypeBuilder<Salary> builder)
        {
            builder.ToTable("Salaries");

            builder.Property(s => s.BasicSalary)
                .HasPrecision(18, 2);

            builder.Property(s => s.Allowances)
                .HasPrecision(18, 2);

            builder.Property(s => s.Deductions)
                .HasPrecision(18, 2);

            builder.Property(s => s.NetSalary)
                .HasPrecision(18, 2);

            // Index
            builder.HasIndex(s => s.EmployeeId);

            // Relationship
            builder.HasOne(s => s.Employee)
                .WithMany(e => e.Salaries)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
