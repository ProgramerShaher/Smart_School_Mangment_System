using MediatR;
using Smart_School_Managment_System.Application.DTOs.Students;

namespace Smart_School_Managment_System.Application.Queries.Students
{
    /// <summary>
    /// استعلام للحصول على طالب واحد بالمعرف - Get Student By Id Query
    /// يستخدم مع MediatR لتطبيق نمط CQRS
    /// يرجع StudentDto إذا تم العثور على الطالب، null إذا لم يتم العثور عليه
    /// </summary>
    public class GetStudentByIdQuery : IRequest<StudentDto>
    {
        /// <summary>
        /// المعرف الفريد للطالب المراد جلب بياناته
        /// </summary>
        public long Id { get; set; }
    }
}
