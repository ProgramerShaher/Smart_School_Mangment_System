using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Students;

namespace Smart_School_Managment_System.Infrastructure.Configurations
{
    /// <summary>
    /// إعدادات كيان التسجيل (Enrollment)
    /// </summary>
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            // العلاقات
            builder.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Section)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.SectionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.AcademicYear)
                .WithMany(ay => ay.Enrollments)
                .HasForeignKey(e => e.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            // منع تكرار تسجيل الطالب في نفس الشعبة لنفس السنة
            // ولكن قد يحتاج الطالب للتسجيل في مواد مختلفة، هنا الافتراض تسجيل في صف/شعبة كاملة
            // للتأكد من عدم الازدواجية المنطقية
        }
    }
}
