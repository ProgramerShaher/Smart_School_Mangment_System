using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Smart_School_Managment_System.Application.DTOs.StudentPortal;
using Smart_School_Managment_System.Application.Queries.StudentPortal;
using Smart_School_Managment_System.Core.Enums;
using Smart_School_Managment_System.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Infrastructure.Handlers.StudentPortal
{
    /// <summary>
    /// Get Student Dashboard Handler
    /// </summary>
    public class GetStudentDashboardQueryHandler : IRequestHandler<GetStudentDashboardQuery, StudentDashboardDto>
    {
        private readonly SchoolDbContext _context;

        public GetStudentDashboardQueryHandler(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<StudentDashboardDto> Handle(GetStudentDashboardQuery request, CancellationToken cancellationToken)
        {
            var dashboard = await _context.Students
                .AsNoTracking()
                .Where(s => s.Id == request.StudentId)
                .Select(s => new StudentDashboardDto
                {
                    StudentId = s.Id,
                    FullName = s.FirstName + " " + s.LastName,
                    AdmissionNumber = s.AdmissionNumber,
                    PhotoUrl = s.PhotoUrl ?? "",
                    Email = s.Email ?? "",
                    Phone = s.Phone ?? "",
                    AcademicStatus = s.Status.ToString(),
                    // Get current enrollment details
                    GradeName = s.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Active)
                        .Select(e => e.Section.Class.Grade.GradeName)
                        .FirstOrDefault() ?? "",
                    ClassName = s.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Active)
                        .Select(e => e.Section.Class.ClassName)
                        .FirstOrDefault() ?? "",
                    SectionName = s.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Active)
                        .Select(e => e.Section.SectionName)
                        .FirstOrDefault() ?? ""
                })
                .FirstOrDefaultAsync(cancellationToken);

            return dashboard;
        }
    }

    /// <summary>
    /// Get Student Grades Handler
    /// </summary>
    public class GetStudentGradesQueryHandler : IRequestHandler<GetStudentGradesQuery, List<StudentGradeDto>>
    {
        private readonly SchoolDbContext _context;

        public GetStudentGradesQueryHandler(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudentGradeDto>> Handle(GetStudentGradesQuery request, CancellationToken cancellationToken)
        {
            var query = _context.ExamResults
                .AsNoTracking()
                .Where(er => er.StudentExam.Enrollment.StudentId == request.StudentId);

            if (request.AcademicYearId.HasValue)
            {
                query = query.Where(er => er.StudentExam.Enrollment.AcademicYearId == request.AcademicYearId.Value);
            }

            var grades = await query
                .Select(er => new StudentGradeDto
                {
                    SubjectName = er.Subject.SubjectName,
                    ExamName = er.StudentExam.Exam.ExamName,
                    Term = er.StudentExam.Exam.Term.ToString(),
                    Score = er.MarksObtained,
                    MaxScore = er.StudentExam.Exam.MaxGrade,
                    Percentage = (er.MarksObtained / er.StudentExam.Exam.MaxGrade) * 100,
                    Grade = er.Grade ?? "",
                    Status = er.IsPassed ? "Pass" : "Fail",
                    ExamDate = er.StudentExam.Exam.ExamDate ?? DateTime.Now
                })
                .OrderByDescending(g => g.ExamDate)
                .ToListAsync(cancellationToken);

            return grades;
        }
    }

    /// <summary>
    /// Get Student Schedule Handler
    /// </summary>
    public class GetStudentScheduleQueryHandler : IRequestHandler<GetStudentScheduleQuery, List<StudentScheduleDto>>
    {
        private readonly SchoolDbContext _context;

        public GetStudentScheduleQueryHandler(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudentScheduleDto>> Handle(GetStudentScheduleQuery request, CancellationToken cancellationToken)
        {
            // Get student's active enrollment
            var activeEnrollment = await _context.Enrollments
                .AsNoTracking()
                .Where(e => e.StudentId == request.StudentId && e.Status == EnrollmentStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (activeEnrollment == null)
            {
                return new List<StudentScheduleDto>();
            }

            // Get timetable for student's section
            var schedule = await _context.Set<Core.Entities.Timetable.TimetablePeriod>()
                .AsNoTracking()
                .Where(t => t.TimetableId == activeEnrollment.SectionId) // Using TimetableId
                .Select(t => new StudentScheduleDto
                {
                    DayOfWeek = t.DayOfWeek.ToString(),
                    PeriodNumber = t.PeriodNumber,
                    StartTime = t.StartTime.ToString(@"hh\:mm"),
                    EndTime = t.EndTime.ToString(@"hh\:mm"),
                    SubjectName = t.Subject.SubjectName,
                    TeacherName = t.Teacher.FirstName + " " + t.Teacher.LastName,
                    RoomNumber = t.RoomNumber ?? ""
                })
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.PeriodNumber)
                .ToListAsync(cancellationToken);

            return schedule;
        }
    }

    /// <summary>
    /// Get Student Finance Handler
    /// </summary>
    public class GetStudentFinanceQueryHandler : IRequestHandler<GetStudentFinanceQuery, StudentFinanceDto>
    {
        private readonly SchoolDbContext _context;

        public GetStudentFinanceQueryHandler(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<StudentFinanceDto> Handle(GetStudentFinanceQuery request, CancellationToken cancellationToken)
        {
            // Get all fees for student
            var fees = await _context.StudentFees
                .AsNoTracking()
                .Where(sf => sf.StudentId == request.StudentId)
                .Select(sf => new FeeDetailDto
                {
                    FeeName = sf.FeeType.FeeTypeName ?? "رسوم دراسية",
                    Amount = sf.Amount,
                    DueDate = sf.DueDate,
                    Status = sf.IsPaid ? "Paid" : (sf.DueDate < DateTime.Now ? "Overdue" : "Pending")
                })
                .ToListAsync(cancellationToken);

            // Get all payments for student (simplified - using StudentFees only)
            var payments = await _context.StudentFees
                .AsNoTracking()
                .Where(sf => sf.StudentId == request.StudentId && sf.IsPaid)
                .Select(sf => new PaymentDetailDto
                {
                    PaymentDate = sf.PaidDate ?? DateTime.Now,
                    Amount = sf.PaidAmount,
                    PaymentMethod = "Cash", // Default
                    ReceiptNumber = sf.Id.ToString()
                })
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync(cancellationToken);

            var totalFees = fees.Sum(f => f.Amount);
            var totalPaid = payments.Sum(p => p.Amount);

            return new StudentFinanceDto
            {
                TotalFees = totalFees,
                TotalPaid = totalPaid,
                RemainingBalance = totalFees - totalPaid,
                FeeDetails = fees,
                PaymentHistory = payments
            };
        }
    }

    /// <summary>
    /// Get Student Notifications Handler
    /// </summary>
    public class GetStudentNotificationsQueryHandler : IRequestHandler<GetStudentNotificationsQuery, List<StudentNotificationDto>>
    {
        private readonly SchoolDbContext _context;

        public GetStudentNotificationsQueryHandler(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudentNotificationDto>> Handle(GetStudentNotificationsQuery request, CancellationToken cancellationToken)
        {
            // Return empty list for now - Notification entity needs to be reviewed
            // TODO: Implement when Notification entity is properly defined
            return new List<StudentNotificationDto>();
        }
    }
}
