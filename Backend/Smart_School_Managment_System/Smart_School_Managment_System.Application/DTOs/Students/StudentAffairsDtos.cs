using System;
using System.Collections.Generic;

using Smart_School_Managment_System.Core.Enums;

namespace Smart_School_Managment_System.Application.DTOs.Students
{
    // ==========================================
    // Student DTOs
    // ==========================================

    /// <summary>
    /// كائن نقل البيانات لعرض معلومات الطالب
    /// يستخدم لإرجاع بيانات الطالب من API
    /// </summary>
    public class StudentDto
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string? SecondName { get; set; }
        public string? ThirdName { get; set; }
        public string? FourthName { get; set; }
        public string? Allergies { get; set; }
        public string? ChronicDiseases { get; set; }
        public string? Medications { get; set; }
        public string? Height { get; set; }
        public string? Weight { get; set; }
        public string? PreviousSchool { get; set; }
        public string? PreviousGrade { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? EmergencyContactRelation { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string AdmissionNumber { get; set; }
        public DateTime AdmissionDate { get; set; }
        public string BloodGroup { get; set; }
        public string PhotoUrl { get; set; }
        public string NationalId { get; set; }
        public string MedicalNotes { get; set; }
        public bool IsActive { get; set; }
        public StudentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// البيانات الأساسية للطالب (للقوائم والعرض المختصر)
    /// </summary>
    public class StudentListDto
    {
        public long Id { get; set; }
        public string FullName { get; set; }
        public string AdmissionNumber { get; set; }
        public string GradeLevel { get; set; } // الصف الدراسي الحالي
        public string SectionName { get; set; } // الشعبة الحالية
        public bool IsActive { get; set; }
        public StudentStatus Status { get; set; }
    }

    /// <summary>
    /// تفاصيل الطالب الكاملة
    /// </summary>
    public class StudentDetailDto
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string AdmissionNumber { get; set; }
        public DateTime AdmissionDate { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string BloodGroup { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string NationalId { get; set; }
        public string MedicalNotes { get; set; }
        public string PhotoUrl { get; set; }
        public bool IsActive { get; set; }
        public StudentStatus Status { get; set; }

        public ICollection<ParentDto> Parents { get; set; }
        public EnrollmentDto CurrentEnrollment { get; set; }
    }

    /// <summary>
    /// بيانات إنشاء طالب جديد
    /// </summary>
    public class CreateStudentDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? NationalId { get; set; }
        public string AdmissionNumber { get; set; }
        public DateTime AdmissionDate { get; set; } = DateTime.UtcNow;
        public string BloodGroup { get; set; }
        public string? MedicalNotes { get; set; }
        public string? PhotoUrl { get; set; } // Added missing field
        
        // يمكن إضافة ولي الأمر مباشرة عند الإنشاء
        public CreateParentDto Parent { get; set; }

        // Academic & Financial Placement
        public long AcademicYearId { get; set; }
        public long GradeId { get; set; }
        public long SectionId { get; set; }
        public long FeePlanId { get; set; }
    }

    /// <summary>
    /// كائن نقل البيانات لتحديث بيانات طالب موجود
    /// </summary>
    public class UpdateStudentDto
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? BloodGroup { get; set; }
        public string? MedicalNotes { get; set; }
        public string? PhotoUrl { get; set; }
    }


    // ==========================================
    // Parent DTOs
    // ==========================================

    public class ParentDto
    {
        public long Id { get; set; }
        public string FullName { get; set; }
        public string Relationship { get; set; } // الأب، الأم...
        public string Phone { get; set; }
        public string? Email { get; set; }
        public string? Occupation { get; set; }
        public bool IsPrimaryContact { get; set; }
        public bool IsEmergencyContact { get; set; }
    }

    public class CreateParentDto
    {
        public string FirstName { get; set; }
        public string? SecondName { get; set; }
        public string? ThirdName { get; set; }
        public string? FourthName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Gender { get; set; }
        public string? NationalId { get; set; }
        public string? Relationship { get; set; }
        public string? Occupation { get; set; }
        public string? WorkPhone { get; set; }
        public bool IsPrimaryContact { get; set; } = true;
        public bool IsEmergencyContact { get; set; } = true;
    }


    // ==========================================
    // Enrollment DTOs
    // ==========================================

    public class EnrollmentDto
    {
        public long Id { get; set; }
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public long SectionId { get; set; }
        public string SectionName { get; set; }
        public long AcademicYearId { get; set; }
        public string AcademicYearName { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; }
    }

    public class CreateEnrollmentDto
    {
        public long StudentId { get; set; }
        public long SectionId { get; set; }
        public long AcademicYearId { get; set; }
    }


    // ==========================================
    // Attendance DTOs
    // ==========================================

    public class AttendanceDto
    {
        public long Id { get; set; }
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } // Present, Absent, Late
        public string Remarks { get; set; }
    }

    public class TakeAttendanceDto
    {
        public long StudentId { get; set; }
        public string Status { get; set; }
        public string? Remarks { get; set; }
    }
    
    /// <summary>
    /// DTO لتسجيل الحضور لمجموعة طلاب (فصل كامل)
    /// </summary>
    public class BatchAttendanceDto
    {
        public DateTime Date { get; set; }
        public List<TakeAttendanceDto> Students { get; set; }
    }

    public class StudentAttendanceReportDto
    {
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int LateDays { get; set; }
        public double AttendancePercentage { get; set; }
        public List<AttendanceDto> DailyRecords { get; set; }
    }
}
