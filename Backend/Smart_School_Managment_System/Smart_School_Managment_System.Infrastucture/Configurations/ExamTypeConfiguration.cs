using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Exams;

namespace Smart_School_Managment_System.Infrastructure.Configurations
{
    /// <summary>
    /// إعدادات Fluent API لكيان نوع الامتحان
    /// </summary>
    public class ExamTypeConfiguration : IEntityTypeConfiguration<ExamType>
    {
        public void Configure(EntityTypeBuilder<ExamType> builder)
        {
            // تعيين اسم الجدول
            builder.ToTable("ExamTypes");

            // الخصائص المطلوبة
            builder.Property(e => e.TypeName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.TypeNameAr)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.WeightPercentage)
                .IsRequired();

            // Unique Index على اسم النوع
            builder.HasIndex(e => e.TypeName)
                .IsUnique()
                .HasDatabaseName("IX_ExamTypes_TypeName");

            // العلاقات
            builder.HasMany(e => e.Exams)
                .WithOne(ex => ex.ExamType)
                .HasForeignKey(ex => ex.ExamTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
