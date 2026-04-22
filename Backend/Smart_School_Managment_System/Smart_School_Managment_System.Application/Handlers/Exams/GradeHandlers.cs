using MediatR;
using Smart_School_Managment_System.Application.Commands.Exams;
using Smart_School_Managment_System.Core.Entities.Exams;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Enums;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Exams
{
    /// <summary>
    /// معالج رصد الدرجات بشكل جماعي
    /// </summary>
    public class BulkGradeEntryHandler : IRequestHandler<BulkGradeEntryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public BulkGradeEntryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(BulkGradeEntryCommand request, CancellationToken cancellationToken)
        {
            // 1. جلب بيانات الامتحان للتحقق من MaxGrade
            var examRepository = _unitOfWork.Repository<Exam>();
            var exam = await examRepository.GetByIdAsync(request.ExamId);
            if (exam == null)
                throw new Exception("الامتحان غير موجود");

            // 2. جلب التسجيلات للتحقق من أن الطلاب مسجلين
            var enrollmentRepository = _unitOfWork.Repository<Enrollment>();
            var enrollments = await enrollmentRepository.GetAllAsync();
            var sectionEnrollments = enrollments
                .Where(e => e.SectionId == request.SectionId && e.Status == EnrollmentStatus.Active)
                .ToList();

            // 3. التحقق من StudentExam وإنشائه إذا لم يكن موجوداً
            var studentExamRepository = _unitOfWork.Repository<StudentExam>();
            var examResultRepository = _unitOfWork.Repository<ExamResult>();

            foreach (var gradeItem in request.Grades)
            {
                // التحقق من التسجيل
                var enrollment = sectionEnrollments.FirstOrDefault(e => e.StudentId == gradeItem.StudentId);
                if (enrollment == null)
                    throw new Exception($"الطالب {gradeItem.StudentId} غير مسجل في هذه الشعبة");

                // التحقق من الدرجة
                if (gradeItem.MarksObtained > exam.MaxGrade)
                    throw new Exception($"الدرجة {gradeItem.MarksObtained} تتجاوز النهاية العظمى {exam.MaxGrade}");

                if (gradeItem.MarksObtained < 0)
                    throw new Exception("الدرجة لا يمكن أن تكون سالبة");

                // البحث عن StudentExam أو إنشاؤه
                var studentExams = await studentExamRepository.GetAllAsync();
                var studentExam = studentExams.FirstOrDefault(se => 
                    se.StudentId == gradeItem.StudentId && 
                    se.ExamId == request.ExamId &&
                    se.EnrollmentId == enrollment.Id);

                if (studentExam == null)
                {
                    studentExam = new StudentExam
                    {
                        StudentId = gradeItem.StudentId,
                        ExamId = request.ExamId,
                        EnrollmentId = enrollment.Id,
                        Status = "Attended",
                        IsActive = true
                    };
                    await studentExamRepository.AddAsync(studentExam);
                    await _unitOfWork.SaveChangesAsync(); // للحصول على Id
                }

                // إنشاء ExamResult
                var examResult = new ExamResult
                {
                    StudentExamId = studentExam.Id,
                    SubjectId = request.SubjectId,
                    MarksObtained = gradeItem.MarksObtained,
                    Remarks = gradeItem.Remarks,
                    IsPassed = gradeItem.MarksObtained >= exam.MinGrade,
                    Grade = CalculateGrade(gradeItem.MarksObtained, exam.MaxGrade),
                    IsActive = true
                };

                await examResultRepository.AddAsync(examResult);
            }

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private string CalculateGrade(decimal marks, decimal maxMarks)
        {
            var percentage = (marks / maxMarks) * 100;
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
    /// معالج تحديث الدرجات بشكل جماعي
    /// </summary>
    public class UpdateBulkGradesHandler : IRequestHandler<UpdateBulkGradesCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateBulkGradesHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateBulkGradesCommand request, CancellationToken cancellationToken)
        {
            var examResultRepository = _unitOfWork.Repository<ExamResult>();

            foreach (var gradeItem in request.Grades)
            {
                var examResult = await examResultRepository.GetByIdAsync(gradeItem.ExamResultId);
                if (examResult == null)
                    throw new Exception($"نتيجة الامتحان {gradeItem.ExamResultId} غير موجودة");

                examResult.MarksObtained = gradeItem.MarksObtained;
                examResult.Remarks = gradeItem.Remarks;
                examResult.UpdatedAt = DateTime.UtcNow;

                examResultRepository.Update(examResult);
            }

            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
