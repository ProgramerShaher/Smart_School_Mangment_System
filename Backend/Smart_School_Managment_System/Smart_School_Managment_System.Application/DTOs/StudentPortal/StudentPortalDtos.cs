using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.DTOs.StudentPortal
{
    /// <summary>
    /// Student Dashboard DTO - ملخص لوحة تحكم الطالب
    /// </summary>
    public class StudentDashboardDto
    {
        public long StudentId { get; set; }
        public string FullName { get; set; }
        public string AdmissionNumber { get; set; }
        public string GradeName { get; set; }
        public string ClassName { get; set; }
        public string SectionName { get; set; }
        public string AcademicStatus { get; set; } // Active, Suspended, etc.
        public string PhotoUrl { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    /// <summary>
    /// Student Grade DTO - درجات الطالب
    /// </summary>
    public class StudentGradeDto
    {
        public string SubjectName { get; set; }
        public string ExamName { get; set; }
        public string Term { get; set; } // First, Second, Final
        public decimal Score { get; set; }
        public decimal MaxScore { get; set; }
        public decimal Percentage { get; set; }
        public string Grade { get; set; } // A+, A, B+, etc.
        public string Status { get; set; } // Pass, Fail
        public DateTime ExamDate { get; set; }
    }

    /// <summary>
    /// Student Schedule DTO - الجدول الدراسي
    /// </summary>
    public class StudentScheduleDto
    {
        public string DayOfWeek { get; set; } // Monday, Tuesday, etc.
        public int PeriodNumber { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string SubjectName { get; set; }
        public string TeacherName { get; set; }
        public string RoomNumber { get; set; }
    }

    /// <summary>
    /// Student Finance Summary DTO - الملخص المالي
    /// </summary>
    public class StudentFinanceDto
    {
        public decimal TotalFees { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal RemainingBalance { get; set; }
        public List<FeeDetailDto> FeeDetails { get; set; }
        public List<PaymentDetailDto> PaymentHistory { get; set; }
    }

    public class FeeDetailDto
    {
        public string FeeName { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } // Paid, Pending, Overdue
    }

    public class PaymentDetailDto
    {
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string ReceiptNumber { get; set; }
    }

    /// <summary>
    /// Student Notification DTO - إشعارات الطالب
    /// </summary>
    public class StudentNotificationDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Type { get; set; } // Info, Warning, Success, Error
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
    }
}
