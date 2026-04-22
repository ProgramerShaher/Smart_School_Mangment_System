using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Attendance;
using Smart_School_Managment_System.Core.Entities.Exams;
using Smart_School_Managment_System.Core.Entities.Fees;
using Smart_School_Managment_System.Core.Entities.Library;
using Smart_School_Managment_System.Core.Entities.Transportation;
using Smart_School_Managment_System.Core.Enums;

namespace Smart_School_Managment_System.Core.Entities.Students
{
    /// <summary>
    /// كيان الطالب - يرث من PersonBase
    /// يحتوي على معلومات الطالب الأكاديمية والشخصية الكاملة لنظام ERP
    /// </summary>
    public class Student : PersonBase
    {
        #region Basic Information
        
        /// <summary>
        /// رقم القيد/التسجيل - فريد لكل طالب
        /// Format: S{Year}-{Sequential} (e.g., S2026-0001)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string AdmissionNumber { get; set; }

        /// <summary>
        /// تاريخ قبول الطالب في المدرسة
        /// </summary>
        [Required]
        public DateTime AdmissionDate { get; set; }

        /// <summary>
        /// الاسم الثاني - لاستكمال الاسم الرباعي
        /// </summary>
        /// <summary>
        /// الاسم الثاني - لاستكمال الاسم الرباعي
        /// </summary>
        [MaxLength(100)]
        public string? SecondName { get; set; }

        /// <summary>
        /// الاسم الثالث - لاستكمال الاسم الرباعي
        /// </summary>
        [MaxLength(100)]
        public string? ThirdName { get; set; }

        /// <summary>
        /// اسم العائلة الكامل - الاسم الرابع
        /// </summary>
        [MaxLength(100)]
        public string? FourthName { get; set; }

        /// <summary>
        /// الاسم الكامل الرباعي - خاصية محسوبة
        /// </summary>
        public string FullQuadName => $"{FirstName} {SecondName} {ThirdName} {FourthName}".Trim();

        #endregion

        #region Identity & Documentation

        /// <summary>
        /// هل لدى الطالب هوية وطنية؟
        /// Used by frontend to show/hide identity fields
        /// </summary>
        public bool HasNationalId { get; set; } = false;

        /// <summary>
        /// الرقم الوطني/الهوية - اختياري (يمكن أن يكون null)
        /// Optional - Can be null if student doesn't have national ID yet
        /// </summary>
        [MaxLength(50)]
        public string? NationalId { get; set; }

        /// <summary>
        /// رقم جواز السفر - اختياري
        /// Optional - Alternative to National ID
        /// </summary>
        [MaxLength(50)]
        public string? PassportNumber { get; set; }

        /// <summary>
        /// تاريخ انتهاء جواز السفر
        /// </summary>
        public DateTime? PassportExpiryDate { get; set; }

        /// <summary>
        /// رقم شهادة الميلاد - اختياري
        /// Optional - Alternative identification document
        /// </summary>
        [MaxLength(100)]
        public string? BirthCertificateNumber { get; set; }

        #endregion

        #region Medical Information

        /// <summary>
        /// فصيلة الدم
        /// </summary>
        [MaxLength(10)]
        public string BloodGroup { get; set; }

        /// <summary>
        /// الحساسية (Allergies)
        /// </summary>
        [MaxLength(500)]
        public string Allergies { get; set; }

        /// <summary>
        /// الأمراض المزمنة
        /// </summary>
        [MaxLength(500)]
        public string ChronicDiseases { get; set; }

        /// <summary>
        /// الأدوية المستخدمة
        /// </summary>
        [MaxLength(500)]
        public string Medications { get; set; }

        /// <summary>
        /// الطول (بالسنتيمتر)
        /// </summary>
        [MaxLength(20)]
        public string Height { get; set; }

        /// <summary>
        /// الوزن (بالكيلوجرام)
        /// </summary>
        [MaxLength(20)]
        public string Weight { get; set; }

        /// <summary>
        /// ملاحظات طبية إضافية
        /// </summary>
        [MaxLength(1000)]
        public string? MedicalNotes { get; set; }

        #endregion

        #region File Attachments (Paths)

        /// <summary>
        /// مسار الصورة الشخصية
        /// </summary>
        [MaxLength(500)]
        public string? PhotoPath { get; set; }

        /// <summary>
        /// مسار صورة شهادة الميلاد
        /// </summary>
        [MaxLength(500)]
        public string? BirthCertificatePath { get; set; }

        /// <summary>
        /// مسار صورة الهوية الوطنية
        /// </summary>
        [MaxLength(500)]
        public string? NationalIdCopyPath { get; set; }

        /// <summary>
        /// مسار التقرير الطبي
        /// </summary>
        [MaxLength(500)]
        public string? MedicalReportPath { get; set; }

        /// <summary>
        /// مسار شهادة المدرسة السابقة
        /// </summary>
        [MaxLength(500)]
        public string? PreviousSchoolCertPath { get; set; }

        /// <summary>
        /// رابط صورة الطالب (للتوافق مع الكود القديم)
        /// </summary>
        [MaxLength(500)]
        public string? PhotoUrl { get; set; }

        #endregion

        #region Previous School Information

        /// <summary>
        /// اسم المدرسة السابقة
        /// </summary>
        [MaxLength(200)]
        public string PreviousSchool { get; set; }

        /// <summary>
        /// الصف/المرحلة في المدرسة السابقة
        /// </summary>
        [MaxLength(50)]
        public string PreviousGrade { get; set; }

        /// <summary>
        /// المعدل في المدرسة السابقة
        /// </summary>
        public decimal? PreviousGPA { get; set; }

        #endregion

        #region Emergency Contact

        /// <summary>
        /// اسم جهة الاتصال في حالات الطوارئ
        /// </summary>
        [MaxLength(100)]
        public string EmergencyContactName { get; set; }

        /// <summary>
        /// رقم هاتف جهة الاتصال في حالات الطوارئ
        /// </summary>
        [MaxLength(20)]
        public string EmergencyContactPhone { get; set; }

        /// <summary>
        /// صلة القرابة لجهة الاتصال في حالات الطوارئ
        /// </summary>
        [MaxLength(100)]
        public string EmergencyContactRelation { get; set; }

        #endregion

        #region Student Status

        /// <summary>
        /// حالة الطالب الحالية
        /// </summary>
        [Required]
        public StudentStatus Status { get; set; } = StudentStatus.Pending;

        #endregion

        #region Navigation Properties

        /// <summary>
        /// تسجيلات الطالب في الشعب والسنوات الدراسية
        /// </summary>
        public virtual ICollection<Enrollment> Enrollments { get; set; }

        /// <summary>
        /// أولياء أمور الطالب
        /// </summary>
        public virtual ICollection<StudentParent> StudentParents { get; set; }

        /// <summary>
        /// سجلات حضور الطالب
        /// </summary>
        public virtual ICollection<StudentAttendance> Attendances { get; set; }

        /// <summary>
        /// امتحانات الطالب
        /// </summary>
        public virtual ICollection<StudentExam> StudentExams { get; set; }

        /// <summary>
        /// رسوم الطالب
        /// </summary>
        public virtual ICollection<StudentFee> StudentFees { get; set; }

        /// <summary>
        /// استعارات الكتب من المكتبة
        /// </summary>
        public virtual ICollection<Loan> Loans { get; set; }

        /// <summary>
        /// اشتراكات النقل
        /// </summary>
        public virtual ICollection<TransportSubscription> TransportSubscriptions { get; set; }

        #endregion
    }
}
