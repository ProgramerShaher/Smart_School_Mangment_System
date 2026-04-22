using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Exams;

namespace Smart_School_Managment_System.Infrastructure.Configurations
{
    /// <summary>
    /// إعدادات Fluent API لكيان الامتحان
    /// </summary>
    public class ExamConfiguration : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
            // تعيين اسم الجدول
            builder.ToTable("Exams");

            // الخصائص المطلوبة
            builder.Property(e => e.ExamName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(e => e.MaxGrade)
                .IsRequired()
                .HasColumnType("decimal(5,2)");

            builder.Property(e => e.MinGrade)
                .IsRequired()
                .HasColumnType("decimal(5,2)");

            builder.Property(e => e.Term)
                .IsRequired();

            // العلاقات
            builder.HasOne(e => e.ExamType)
                .WithMany(et => et.Exams)
                .HasForeignKey(e => e.ExamTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Subject)
                .WithMany(s => s.Exams)
                .HasForeignKey(e => e.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Grade)
                .WithMany()
                .HasForeignKey(e => e.GradeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.AcademicYear)
                .WithMany(ay => ay.Exams)
                .HasForeignKey(e => e.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            // Index مركب لمنع التكرار
            builder.HasIndex(e => new { e.SubjectId, e.GradeId, e.ExamTypeId, e.AcademicYearId, e.Term })
                .IsUnique()
                .HasDatabaseName("IX_Exams_Unique_Setup");
        }
    }
}
