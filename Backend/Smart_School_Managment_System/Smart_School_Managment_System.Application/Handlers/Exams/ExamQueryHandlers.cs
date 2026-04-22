using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.DTOs.Exams;
using Smart_School_Managment_System.Application.Queries.Exams;
using Smart_School_Managment_System.Core.Entities.Exams;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Enums;
using Smart_School_Managment_System.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Exams
{
    /// <summary>
    /// معالج استعلام جلب الامتحانات حسب الصف
    /// </summary>
    public class GetExamsByGradeHandler : IRequestHandler<GetExamsByGradeQuery, List<ExamSetupDto>>
    {
        private readonly IRepository<Exam> _examRepository;
        private readonly IMapper _mapper;

        public GetExamsByGradeHandler(IRepository<Exam> examRepository, IMapper mapper)
        {
            _examRepository = examRepository;
            _mapper = mapper;
        }

        public async Task<List<ExamSetupDto>> Handle(GetExamsByGradeQuery request, CancellationToken cancellationToken)
        {
            var exams = await _examRepository.GetAllAsync();
            
            var filtered = exams.Where(e => e.GradeId == request.GradeId);

            if (request.AcademicYearId.HasValue)
                filtered = filtered.Where(e => e.AcademicYearId == request.AcademicYearId.Value);

            if (request.Term.HasValue)
                filtered = filtered.Where(e => e.Term == request.Term.Value);

            return _mapper.Map<List<ExamSetupDto>>(filtered.ToList());
        }
    }

    /// <summary>
    /// معالج استعلام جلب الدرجات حسب الامتحان والشعبة
    /// </summary>
    public class GetGradesByExamAndSectionHandler : IRequestHandler<GetGradesByExamAndSectionQuery, List<StudentGradeDto>>
    {
        private readonly IRepository<ExamResult> _examResultRepository;
        private readonly IRepository<Enrollment> _enrollmentRepository;
        private readonly IMapper _mapper;

        public GetGradesByExamAndSectionHandler(
            IRepository<ExamResult> examResultRepository,
            IRepository<Enrollment> enrollmentRepository,
            IMapper mapper)
        {
            _examResultRepository = examResultRepository;
            _enrollmentRepository = enrollmentRepository;
            _mapper = mapper;
        }

        public async Task<List<StudentGradeDto>> Handle(GetGradesByExamAndSectionQuery request, CancellationToken cancellationToken)
        {
            // جلب التسجيلات في الشعبة
            var enrollments = await _enrollmentRepository.GetAllAsync();
            var sectionEnrollments = enrollments
                .Where(e => e.SectionId == request.SectionId && e.Status == EnrollmentStatus.Active)
                .Select(e => e.StudentId)
                .ToList();

            // جلب النتائج
            var results = await _examResultRepository.GetAllAsync();
            var examResults = results
                .Where(r => r.StudentExam.ExamId == request.ExamId && 
                           sectionEnrollments.Contains(r.StudentExam.StudentId))
                .ToList();

            return _mapper.Map<List<StudentGradeDto>>(examResults);
        }
    }

    /// <summary>
    /// معالج استعلام كشف درجات الطالب
    /// </summary>
    public class GetStudentReportHandler : IRequestHandler<GetStudentReportQuery, StudentReportDto>
    {
        private readonly IRepository<ExamResult> _examResultRepository;
        private readonly IRepository<Student> _studentRepository;
        private readonly IRepository<Enrollment> _enrollmentRepository;

        public GetStudentReportHandler(
            IRepository<ExamResult> examResultRepository,
            IRepository<Student> studentRepository,
            IRepository<Enrollment> enrollmentRepository)
        {
            _examResultRepository = examResultRepository;
            _studentRepository = studentRepository;
            _enrollmentRepository = enrollmentRepository;
        }

        public async Task<StudentReportDto> Handle(GetStudentReportQuery request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId);
            if (student == null)
                throw new System.Exception("الطالب غير موجود");

            // جلب تسجيل الطالب
            var enrollments = await _enrollmentRepository.GetAllAsync();
            var enrollment = enrollments.FirstOrDefault(e => 
                e.StudentId == request.StudentId && 
                e.AcademicYearId == request.AcademicYearId &&
                e.Status == EnrollmentStatus.Active);

            if (enrollment == null)
                throw new System.Exception("الطالب غير مسجل في هذه السنة الدراسية");

            // جلب النتائج
            var results = await _examResultRepository.GetAllAsync();
            var studentResults = results
                .Where(r => r.StudentExam.StudentId == request.StudentId &&
                           r.StudentExam.Exam.AcademicYearId == request.AcademicYearId)
                .ToList();

            if (request.Term.HasValue)
                studentResults = studentResults.Where(r => r.StudentExam.Exam.Term == request.Term.Value).ToList();

            var subjectGrades = studentResults
                .GroupBy(r => r.SubjectId)
                .Select(g => new SubjectGradeDto
                {
                    SubjectName = g.First().Subject.SubjectName,
                    MaxGrade = g.Sum(r => r.StudentExam.Exam.MaxGrade),
                    MarksObtained = g.Sum(r => r.MarksObtained),
                    Grade = CalculateOverallGrade(g.Sum(r => r.MarksObtained), g.Sum(r => r.StudentExam.Exam.MaxGrade)),
                    IsPassed = g.All(r => r.IsPassed)
                })
                .ToList();

            var totalMarks = subjectGrades.Sum(s => s.MaxGrade);
            var obtainedMarks = subjectGrades.Sum(s => s.MarksObtained);

            return new StudentReportDto
            {
                StudentId = student.Id,
                StudentName = $"{student.FirstName} {student.LastName}",
                GradeName = enrollment.Section?.Class?.Grade?.GradeName,
                SectionName = enrollment.Section?.SectionName,
                AcademicYear = enrollment.AcademicYear?.YearName,
                Subjects = subjectGrades,
                TotalMarks = totalMarks,
                ObtainedMarks = obtainedMarks,
                Percentage = totalMarks > 0 ? (double)(obtainedMarks / totalMarks * 100) : 0,
                OverallGrade = CalculateOverallGrade(obtainedMarks, totalMarks),
                Rank = 0 // سيتم حسابه لاحقاً
            };
        }

        private string CalculateOverallGrade(decimal obtained, decimal total)
        {
            if (total == 0) return "N/A";
            var percentage = (obtained / total) * 100;
            if (percentage >= 90) return "A+";
            if (percentage >= 85) return "A";
            if (percentage >= 80) return "B+";
            if (percentage >= 75) return "B";
            if (percentage >= 70) return "C+";
            if (percentage >= 65) return "C";
            if (percentage >= 60) return "D";
            return "F";
        }
    }

    /// <summary>
    /// معالج استعلام الإحصائيات الصفية
    /// </summary>
    public class GetClassStatisticsHandler : IRequestHandler<GetClassStatisticsQuery, ClassStatisticsDto>
    {
        private readonly IRepository<Exam> _examRepository;
        private readonly IRepository<ExamResult> _examResultRepository;

        public GetClassStatisticsHandler(
            IRepository<Exam> examRepository,
            IRepository<ExamResult> examResultRepository)
        {
            _examRepository = examRepository;
            _examResultRepository = examResultRepository;
        }

        public async Task<ClassStatisticsDto> Handle(GetClassStatisticsQuery request, CancellationToken cancellationToken)
        {
            var exam = await _examRepository.GetByIdAsync(request.ExamId);
            if (exam == null)
                throw new System.Exception("الامتحان غير موجود");

            var results = await _examResultRepository.GetAllAsync();
            var examResults = results.Where(r => r.StudentExam.ExamId == request.ExamId).ToList();

            var totalStudents = examResults.Select(r => r.StudentExam.StudentId).Distinct().Count();
            var passedStudents = examResults.GroupBy(r => r.StudentExam.StudentId)
                .Count(g => g.All(r => r.IsPassed));

            var subjectStats = examResults
                .GroupBy(r => r.SubjectId)
                .Select(g => new SubjectStatisticsDto
                {
                    SubjectName = g.First().Subject.SubjectName,
                    AverageMark = g.Average(r => r.MarksObtained),
                    HighestMark = g.Max(r => r.MarksObtained),
                    LowestMark = g.Min(r => r.MarksObtained),
                    PassPercentage = totalStudents > 0 ? (double)g.Count(r => r.IsPassed) / totalStudents * 100 : 0
                })
                .ToList();

            return new ClassStatisticsDto
            {
                ExamId = exam.Id,
                ExamName = exam.ExamName,
                TotalStudents = totalStudents,
                PassedStudents = passedStudents,
                FailedStudents = totalStudents - passedStudents,
                PassPercentage = totalStudents > 0 ? (double)passedStudents / totalStudents * 100 : 0,
                HighestMark = examResults.Any() ? examResults.Max(r => r.MarksObtained) : 0,
                LowestMark = examResults.Any() ? examResults.Min(r => r.MarksObtained) : 0,
                AverageMark = examResults.Any() ? examResults.Average(r => r.MarksObtained) : 0,
                SubjectStats = subjectStats
            };
        }
    }

    /// <summary>
    /// معالج استعلام أوائل الطلاب
    /// </summary>
    public class GetTopStudentsHandler : IRequestHandler<GetTopStudentsQuery, List<TopStudentDto>>
    {
        private readonly IRepository<ExamResult> _examResultRepository;
        private readonly IRepository<Enrollment> _enrollmentRepository;

        public GetTopStudentsHandler(
            IRepository<ExamResult> examResultRepository,
            IRepository<Enrollment> enrollmentRepository)
        {
            _examResultRepository = examResultRepository;
            _enrollmentRepository = enrollmentRepository;
        }

        public async Task<List<TopStudentDto>> Handle(GetTopStudentsQuery request, CancellationToken cancellationToken)
        {
            // جلب طلاب الصف
            var enrollments = await _enrollmentRepository.GetAllAsync();
            var gradeEnrollments = enrollments
                .Where(e => e.Section.Class.GradeId == request.GradeId &&
                           e.AcademicYearId == request.AcademicYearId &&
                           e.Status == EnrollmentStatus.Active)
                .ToList();

            var results = await _examResultRepository.GetAllAsync();
            
            // حساب المجموع لكل طالب
            var studentTotals = gradeEnrollments
                .Select(e => new
                {
                    Student = e.Student,
                    Results = results.Where(r => 
                        r.StudentExam.StudentId == e.StudentId &&
                        r.StudentExam.Exam.AcademicYearId == request.AcademicYearId &&
                        (!request.Term.HasValue || r.StudentExam.Exam.Term == request.Term.Value))
                        .ToList()
                })
                .Where(x => x.Results.Any())
                .Select(x => new TopStudentDto
                {
                    StudentId = x.Student.Id,
                    StudentName = $"{x.Student.FirstName} {x.Student.LastName}",
                    AdmissionNumber = x.Student.AdmissionNumber,
                    TotalMarks = x.Results.Sum(r => r.MarksObtained),
                    Percentage = x.Results.Any() ? 
                        (double)(x.Results.Sum(r => r.MarksObtained) / x.Results.Sum(r => r.StudentExam.Exam.MaxGrade) * 100) : 0
                })
                .OrderByDescending(x => x.TotalMarks)
                .Take(request.TopCount)
                .ToList();

            // إضافة الترتيب
            for (int i = 0; i < studentTotals.Count; i++)
            {
                studentTotals[i].Rank = i + 1;
            }

            return studentTotals;
        }
    }
}
