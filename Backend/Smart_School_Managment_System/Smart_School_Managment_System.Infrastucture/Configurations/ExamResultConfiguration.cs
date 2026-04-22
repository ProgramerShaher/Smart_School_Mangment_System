using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Exams;

namespace Smart_School_Managment_System.Infrastructure.Configurations
{
    /// <summary>
    /// إعدادات Fluent API لكيان نتيجة الامتحان
    /// </summary>
    public class ExamResultConfiguration : IEntityTypeConfiguration<ExamResult>
    {
        public void Configure(EntityTypeBuilder<ExamResult> builder)
        {
            // تعيين اسم الجدول
            builder.ToTable("ExamResults");

            // الخصائص المطلوبة
            builder.Property(e => e.MarksObtained)
                .IsRequired()
                .HasColumnType("decimal(5,2)");

            builder.Property(e => e.Grade)
                .HasMaxLength(10);

            builder.Property(e => e.Remarks)
                .HasMaxLength(500);

            // العلاقات
            builder.HasOne(e => e.StudentExam)
                .WithMany(se => se.ExamResults)
                .HasForeignKey(e => e.StudentExamId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Subject)
                .WithMany(s => s.ExamResults)
                .HasForeignKey(e => e.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Teacher)
                .WithMany()
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            // Index مركب لمنع تكرار الدرجة لنفس الطالب والمادة
            builder.HasIndex(e => new { e.StudentExamId, e.SubjectId })
                .IsUnique()
                .HasDatabaseName("IX_ExamResults_Unique_StudentSubject");
        }
    }
}
