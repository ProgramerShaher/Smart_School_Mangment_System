using MediatR;
using Smart_School_Managment_System.Application.DTOs.Academic;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Academic
{
    /// <summary>
    /// استعلام للحصول على جميع المراحل الدراسية - Get All Grades Query
    /// يستخدم لجلب قائمة المراحل (الصفوف)
    /// يرجع قائمة من GradeDto
    /// </summary>
    public class GetAllGradesQuery : IRequest<List<GradeDto>>
    {
        /// <summary>
        /// فلترة حسب حالة النشاط (اختياري)
        /// null = جميع المراحل، true = النشطة فقط، false = المعطلة فقط
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// ترتيب حسب رقم المرحلة (افتراضي: true)
        /// </summary>
        public bool OrderByLevel { get; set; } = true;
    }

    /// <summary>
    /// استعلام للحصول على جميع الصفوف الدراسية - Get All Classes Query
    /// يستخدم لجلب قائمة الصفوف
    /// يرجع قائمة من ClassDto
    /// </summary>
    public class GetAllClassesQuery : IRequest<List<ClassDto>>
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
        /// </summary>
        public bool? IsActive { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على الصفوف التابعة لمرحلة معينة - Get Classes By Grade Query
    /// يستخدم لجلب جميع الصفوف في مرحلة دراسية محددة
    /// يرجع قائمة من ClassDto
    /// </summary>
    public class GetClassesByGradeQuery : IRequest<List<ClassDto>>
    {
        /// <summary>
        /// معرف المرحلة الدراسية (مطلوب)
        /// </summary>
        public long GradeId { get; set; }

        /// <summary>
        /// فلترة حسب حالة النشاط (اختياري)
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
