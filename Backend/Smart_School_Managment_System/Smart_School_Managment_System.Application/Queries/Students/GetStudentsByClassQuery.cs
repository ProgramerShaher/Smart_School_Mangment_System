using MediatR;
using Smart_School_Managment_System.Application.DTOs.Students;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Students
{
    /// <summary>
    /// استعلام لجلب طلاب صف معين (عبر الشعب التابعة له)
    /// </summary>
    public class GetStudentsByClassQuery : IRequest<List<StudentListDto>>
    {
        public long ClassId { get; set; }
    }
}
