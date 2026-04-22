using MediatR;
using Smart_School_Managment_System.Application.DTOs.Academic;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Academic
{
    /// <summary>
    /// استعلام للحصول على جميع المواد الدراسية - Get All Subjects Query
    /// يستخدم لجلب المواد مع إمكانية الفلترة حسب المستوى الدراسي
    /// يرجع قائمة من SubjectDto
    /// </summary>
    public class GetAllSubjectsQuery : IRequest<List<SubjectDto>>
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
        /// فلترة حسب المستوى الدراسي (اختياري)
        /// null = جميع المواد
        /// </summary>
        public long? GradeId { get; set; }

        /// <summary>
        /// فلترة حسب نوع المادة (اختياري)
        /// null = جميع المواد، true = اختيارية فقط، false = إجبارية فقط
        /// </summary>
        public bool? IsOptional { get; set; }

        /// <summary>
        /// فلترة حسب حالة النشاط (اختياري)
        /// </summary>
        public bool? IsActive { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على مادة واحدة بالمعرف - Get Subject By Id Query
    /// يستخدم لجلب تفاصيل مادة دراسية محددة
    /// يرجع SubjectDto أو null إذا لم يتم العثور على المادة
    /// </summary>
    public class GetSubjectByIdQuery : IRequest<SubjectDto>
    {
        /// <summary>
        /// المعرف الفريد للمادة (مطلوب)
        /// </summary>
        public long Id { get; set; }
    }
}
