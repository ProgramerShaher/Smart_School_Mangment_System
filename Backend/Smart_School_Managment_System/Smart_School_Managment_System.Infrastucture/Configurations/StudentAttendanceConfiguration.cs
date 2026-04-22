using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Attendance;

namespace Smart_School_Managment_System.Infrastructure.Configurations
{
    /// <summary>
    /// إعدادات كيان الحضور والغياب (StudentAttendance)
    /// </summary>
    public class StudentAttendanceConfiguration : IEntityTypeConfiguration<StudentAttendance>
    {
        public void Configure(EntityTypeBuilder<StudentAttendance> builder)
        {
            // فهرس مركب لمنع تكرار الحضور لنفس الطالب في نفس اليوم
            // ملاحظة: قد يكون للطالب أكثر من حضور اذا كان الحضور بالحصة، لكن هنا يبدو يومي
            builder.HasIndex(a => new { a.StudentId, a.Date }).IsUnique();

            // العلاقات
            builder.HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
