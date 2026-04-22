using MediatR;
using Smart_School_Managment_System.Application.DTOs.Academic;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Academic
{
    /// <summary>
    /// استعلام للحصول على الجدول الدراسي لصف معين - Get Timetable By Class Query
    /// يستخدم لجلب جدول حصص صف/شعبة محددة
    /// يرجع TimetableDto مع جميع الحصص
    /// </summary>
    public class GetTimetableByClassQuery : IRequest<TimetableDto>
    {
        /// <summary>
        /// معرف الصف/الشعبة (مطلوب)
        /// </summary>
        public long ClassId { get; set; }

        /// <summary>
        /// معرف السنة الدراسية (اختياري)
        /// null = السنة الحالية
        /// </summary>
        public long? AcademicYearId { get; set; }

        /// <summary>
        /// الفصل الدراسي (اختياري)
        /// null = الفصل الحالي
        /// </summary>
        public string Semester { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على الجدول الدراسي لمعلم معين - Get Timetable By Teacher Query
    /// يستخدم لجلب جميع حصص معلم محدد
    /// يرجع قائمة من TimetablePeriodDto
    /// </summary>
    public class GetTimetableByTeacherQuery : IRequest<List<TimetablePeriodDto>>
    {
        /// <summary>
        /// معرف المعلم (مطلوب)
        /// </summary>
        public long TeacherId { get; set; }

        /// <summary>
        /// معرف السنة الدراسية (اختياري)
        /// null = السنة الحالية
        /// </summary>
        public long? AcademicYearId { get; set; }

        /// <summary>
        /// الفصل الدراسي (اختياري)
        /// null = الفصل الحالي
        /// </summary>
        public string Semester { get; set; }

        /// <summary>
        /// فلترة حسب اليوم (اختياري)
        /// null = جميع الأيام، قيمة محددة = يوم معين فقط
        /// </summary>
        public string DayOfWeek { get; set; }
    }
}
