using MediatR;
using Smart_School_Managment_System.Application.DTOs.StudentPortal;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.StudentPortal
{
    /// <summary>
    /// Get Student Dashboard Query
    /// </summary>
    public class GetStudentDashboardQuery : IRequest<StudentDashboardDto>
    {
        public long StudentId { get; set; }
    }

    /// <summary>
    /// Get Student Grades Query
    /// </summary>
    public class GetStudentGradesQuery : IRequest<List<StudentGradeDto>>
    {
        public long StudentId { get; set; }
        public long? AcademicYearId { get; set; } // Optional: filter by year
    }

    /// <summary>
    /// Get Student Schedule Query
    /// </summary>
    public class GetStudentScheduleQuery : IRequest<List<StudentScheduleDto>>
    {
        public long StudentId { get; set; }
    }

    /// <summary>
    /// Get Student Finance Query
    /// </summary>
    public class GetStudentFinanceQuery : IRequest<StudentFinanceDto>
    {
        public long StudentId { get; set; }
    }

    /// <summary>
    /// Get Student Notifications Query
    /// </summary>
    public class GetStudentNotificationsQuery : IRequest<List<StudentNotificationDto>>
    {
        public long StudentId { get; set; }
        public bool OnlyUnread { get; set; } = false;
    }
}
