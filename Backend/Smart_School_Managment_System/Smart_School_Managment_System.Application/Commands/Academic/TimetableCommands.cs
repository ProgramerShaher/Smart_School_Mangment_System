using MediatR;
using Smart_School_Managment_System.Application.DTOs.Academic;
using System;

namespace Smart_School_Managment_System.Application.Commands.Academic
{
    /// <summary>
    /// أمر إنشاء جدول دراسي جديد - Create Timetable Command
    /// يستخدم لإنشاء جدول لشعبة في سنة دراسية معينة
    /// يرجع TimetableDto عند النجاح
    /// </summary>
    public class CreateTimetableCommand : IRequest<TimetableDto>
    {
        /// <summary>
        /// معرف الشعبة (مطلوب)
        /// </summary>
        public long SectionId { get; set; }

        /// <summary>
        /// معرف السنة الدراسية (مطلوب)
        /// </summary>
        public long AcademicYearId { get; set; }

        /// <summary>
        /// الفصل الدراسي (مطلوب) - مثال: "الفصل الأول"
        /// </summary>
        public string Semester { get; set; }

        /// <summary>
        /// تاريخ بداية سريان الجدول (مطلوب)
        /// </summary>
        public DateTime EffectiveFrom { get; set; }

        /// <summary>
        /// تاريخ نهاية سريان الجدول (اختياري)
        /// </summary>
        public DateTime? EffectiveTo { get; set; }
    }

    /// <summary>
    /// أمر إنشاء فترة جدول (حصة) جديدة - Create Timetable Period Command
    /// يستخدم لإضافة حصة دراسية إلى الجدول
    /// يرجع TimetablePeriodDto عند النجاح
    /// </summary>
    public class CreateTimetablePeriodCommand : IRequest<TimetablePeriodDto>
    {
        /// <summary>
        /// معرف الجدول (مطلوب)
        /// </summary>
        public long TimetableId { get; set; }

        /// <summary>
        /// اليوم (مطلوب) - مثال: "الأحد", "الاثنين"
        /// </summary>
        public string DayOfWeek { get; set; }

        /// <summary>
        /// رقم الحصة في اليوم (مطلوب) - مثال: 1, 2, 3
        /// </summary>
        public int PeriodNumber { get; set; }

        /// <summary>
        /// معرف المادة (مطلوب)
        /// </summary>
        public long SubjectId { get; set; }

        /// <summary>
        /// معرف المعلم (مطلوب)
        /// </summary>
        public long TeacherId { get; set; }

        /// <summary>
        /// وقت بداية الحصة (مطلوب) - مثال: 08:00
        /// </summary>
        public TimeSpan StartTime { get; set; }

        /// <summary>
        /// وقت نهاية الحصة (مطلوب) - مثال: 09:00
        /// </summary>
        public TimeSpan EndTime { get; set; }

        /// <summary>
        /// مدة الحصة بالدقائق (مطلوب) - مثال: 45
        /// </summary>
        public int Duration { get; set; }

        /// <summary>
        /// نوع الحصة (اختياري) - مثال: "محاضرة", "معمل"
        /// </summary>
        public string PeriodType { get; set; }

        /// <summary>
        /// رقم القاعة/الغرفة (اختياري) - مثال: "A101"
        /// </summary>
        public string RoomNumber { get; set; }
    }
}
