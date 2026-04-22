using MediatR;
using Smart_School_Managment_System.Application.DTOs.Students;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Attendance
{
    /// <summary>
    /// استعلام تقرير غياب الطالب
    /// </summary>
    public class GetStudentAttendanceReportQuery : IRequest<StudentAttendanceReportDto>
    {
        public long StudentId { get; set; }
    }
}
