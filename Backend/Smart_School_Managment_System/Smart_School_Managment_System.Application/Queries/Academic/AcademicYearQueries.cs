using MediatR;
using Smart_School_Managment_System.Application.DTOs.Academic;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Academic
{
    /// <summary>
    /// استعلام للحصول على جميع السنوات الدراسية - Get All Academic Years Query
    /// يستخدم مع MediatR لتطبيق نمط CQRS
    /// يرجع قائمة من AcademicYearDto
    /// </summary>
    public class GetAllAcademicYearsQuery : IRequest<List<AcademicYearDto>>
    {
        /// <summary>
        /// رقم الصفحة (افتراضي: 1)
        /// </summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// عدد السجلات في الصفحة (افتراضي: 10)
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// فلترة حسب حالة النشاط (اختياري)
        /// null = جميع السنوات، true = النشطة فقط، false = المغلقة فقط
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// فلترة حسب السنة الحالية (اختياري)
        /// null = جميع السنوات، true = السنة الحالية فقط
        /// </summary>
        public bool? IsCurrent { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على جميع الفصول الدراسية - Get All Semesters Query
    /// يستخدم لجلب الفصول الدراسية مع إمكانية الفلترة حسب السنة الدراسية
    /// يرجع قائمة من SemesterDto
    /// </summary>
    public class GetAllSemestersQuery : IRequest<List<SemesterDto>>
    {
        /// <summary>
        /// معرف السنة الدراسية للفلترة (اختياري)
        /// null = جميع الفصول، قيمة محددة = فصول سنة معينة فقط
        /// </summary>
        public long? AcademicYearId { get; set; }

        /// <summary>
        /// فلترة حسب حالة النشاط (اختياري)
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
