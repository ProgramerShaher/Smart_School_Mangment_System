using MediatR;
using Smart_School_Managment_System.Application.DTOs.Exams;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Exams
{
    /// <summary>
    /// استعلام جلب الامتحانات حسب الصف الدراسي
    /// </summary>
    public class GetExamsByGradeQuery : IRequest<List<ExamSetupDto>>
    {
        public long GradeId { get; set; }
        public long? AcademicYearId { get; set; } // اختياري
        public int? Term { get; set; } // اختياري
    }

    /// <summary>
    /// استعلام جلب الدرجات حسب الامتحان والشعبة
    /// </summary>
    public class GetGradesByExamAndSectionQuery : IRequest<List<StudentGradeDto>>
    {
        public long ExamId { get; set; }
        public long SectionId { get; set; }
    }

    /// <summary>
    /// استعلام كشف درجات الطالب (شهادة الطالب)
    /// </summary>
    public class GetStudentReportQuery : IRequest<StudentReportDto>
    {
        public long StudentId { get; set; }
        public long AcademicYearId { get; set; }
        public int? Term { get; set; } // اختياري
    }

    /// <summary>
    /// استعلام الإحصائيات الصفية للامتحان
    /// </summary>
    public class GetClassStatisticsQuery : IRequest<ClassStatisticsDto>
    {
        public long ExamId { get; set; }
    }

    /// <summary>
    /// استعلام أوائل الطلاب
    /// </summary>
    public class GetTopStudentsQuery : IRequest<List<TopStudentDto>>
    {
        public long GradeId { get; set; }
        public long AcademicYearId { get; set; }
        public int? Term { get; set; }
        public int TopCount { get; set; } = 10; // أول 10 طلاب افتراضياً
    }
}
