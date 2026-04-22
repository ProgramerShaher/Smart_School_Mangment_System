using MediatR;
using Smart_School_Managment_System.Application.DTOs.Students;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Students
{
    /// <summary>
    /// استعلام للحصول على قائمة الطلاب مع دعم Pagination - Get All Students Query
    /// يستخدم مع MediatR لتطبيق نمط CQRS
    /// يطبق Global Query Filter تلقائياً (IsDeleted == false)
    /// يرجع قائمة من StudentDto
    /// </summary>
    public class GetAllStudentsQuery : IRequest<List<StudentDto>>
    {
        /// <summary>
        /// رقم الصفحة المطلوبة (الافتراضي: 1)
        /// </summary>
        public int PageNumber { get; set; } = 1;

        /// <summary>
        /// عدد السجلات في كل صفحة (الافتراضي: 10)
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
