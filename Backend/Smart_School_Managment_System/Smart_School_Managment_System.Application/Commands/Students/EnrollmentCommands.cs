using MediatR;
using Smart_School_Managment_System.Application.DTOs.Students;

namespace Smart_School_Managment_System.Application.Commands.Students
{
    /// <summary>
    /// أمر تسجيل طالب في شعبة دراسية
    /// </summary>
    public class EnrollStudentInClassCommand : IRequest<long>
    {
        public long StudentId { get; set; }
        public long SectionId { get; set; }
        public long AcademicYearId { get; set; }
    }
}
