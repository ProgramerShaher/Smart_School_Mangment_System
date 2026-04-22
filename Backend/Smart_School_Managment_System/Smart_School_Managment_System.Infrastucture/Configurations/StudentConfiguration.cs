using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Students;

namespace Smart_School_Managment_System.Infrastructure.Configurations
{
    /// <summary>
    /// إعدادات كيان Student باستخدام Fluent API
    /// </summary>
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            // Indexes
            builder.HasIndex(s => s.AdmissionNumber).IsUnique();
            builder.HasIndex(s => new { s.FirstName, s.LastName });

            // Relationships
            builder.HasMany(s => s.Enrollments)
                .WithOne(e => e.Student)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.StudentParents)
                .WithOne(sp => sp.Student)
                .HasForeignKey(sp => sp.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Attendances)
                .WithOne(sa => sa.Student)
                .HasForeignKey(sa => sa.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.StudentExams)
                .WithOne(se => se.Student)
                .HasForeignKey(se => se.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.StudentFees)
                .WithOne(sf => sf.Student)
                .HasForeignKey(sf => sf.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Loans)
                .WithOne(l => l.Student)
                .HasForeignKey(l => l.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
