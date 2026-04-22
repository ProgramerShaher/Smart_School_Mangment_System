using MediatR;
using Smart_School_Managment_System.Application.DTOs.Academic;
using System;

namespace Smart_School_Managment_System.Application.Commands.Academic
{
    /// <summary>
    /// أمر إنشاء سنة دراسية جديدة - Create Academic Year Command
    /// يستخدم مع MediatR لتطبيق نمط CQRS
    /// يرجع AcademicYearDto عند النجاح
    /// </summary>
    public class CreateAcademicYearCommand : IRequest<AcademicYearDto>
    {
        /// <summary>
        /// اسم السنة الدراسية (مطلوب) - مثال: "2025-2026"
        /// </summary>
        public string YearName { get; set; }

        /// <summary>
        /// تاريخ بداية السنة الدراسية (مطلوب)
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// تاريخ نهاية السنة الدراسية (مطلوب)
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// هل هذه هي السنة الدراسية الحالية؟ (افتراضي: false)
        /// </summary>
        public bool IsCurrent { get; set; } = false;
    }

    /// <summary>
    /// أمر تحديث حالة السنة الدراسية - Update Academic Year Command
    /// يستخدم لتحديث حالة السنة (فعال/مغلق) أو تعيينها كسنة حالية
    /// يرجع AcademicYearDto عند النجاح
    /// </summary>
    public class UpdateAcademicYearCommand : IRequest<AcademicYearDto>
    {
        /// <summary>
        /// المعرف الفريد للسنة الدراسية (مطلوب)
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// هل هذه هي السنة الدراسية الحالية؟
        /// </summary>
        public bool? IsCurrent { get; set; }

        /// <summary>
        /// حالة نشاط السنة الدراسية (فعال/مغلق)
        /// </summary>
        public bool? IsActive { get; set; }
    }

    /// <summary>
    /// أمر إنشاء فصل دراسي جديد - Create Semester Command
    /// يستخدم لإضافة فصل دراسي (ترم) وربطه بسنة دراسية معينة
    /// يرجع SemesterDto عند النجاح
    /// </summary>
    public class CreateSemesterCommand : IRequest<SemesterDto>
    {
        /// <summary>
        /// اسم الفصل الدراسي (مطلوب) - مثال: "الفصل الأول"
        /// </summary>
        public string SemesterName { get; set; }

        /// <summary>
        /// معرف السنة الدراسية (مطلوب)
        /// </summary>
        public long AcademicYearId { get; set; }

        /// <summary>
        /// تاريخ بداية الفصل الدراسي (مطلوب)
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// تاريخ نهاية الفصل الدراسي (مطلوب)
        /// </summary>
        public DateTime EndDate { get; set; }
    }
}
