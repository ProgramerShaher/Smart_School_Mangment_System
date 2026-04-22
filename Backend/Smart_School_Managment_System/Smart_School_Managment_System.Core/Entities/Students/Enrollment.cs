using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Exams;

namespace Smart_School_Managment_System.Core.Entities.Students
{
    /// <summary>
    /// كيان تسجيل الطالب - يربط الطالب بالشعبة والسنة الدراسية
    /// </summary>
    public class Enrollment : EntityBase
    {
        /// <summary>
        /// معرف الطالب - Foreign Key
        /// </summary>
        [Required]
        public long StudentId { get; set; }

        /// <summary>
        /// معرف الشعبة - Foreign Key
        /// </summary>
        [Required]
        public long SectionId { get; set; }

        /// <summary>
        /// معرف السنة الدراسية - Foreign Key
        /// </summary>
        [Required]
        public long AcademicYearId { get; set; }

        /// <summary>
        /// تاريخ التسجيل في الشعبة
        /// </summary>
        [Required]
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// حالة التسجيل
        /// Enrollment Status (Active, Promoted, Suspended, etc.)
        /// </summary>
        [Required]
        public Enums.EnrollmentStatus Status { get; set; } = Enums.EnrollmentStatus.Active;

        /// <summary>
        /// تاريخ إنهاء/إغلاق التسجيل
        /// Date when enrollment was completed/closed
        /// </summary>
        public DateTime? CompletionDate { get; set; }

        /// <summary>
        /// ملاحظات على التسجيل
        /// Notes about this enrollment (reason for transfer, promotion details, etc.)
        /// </summary>
        [MaxLength(500)]
        public string? Notes { get; set; }

        // Navigation Properties

        /// <summary>
        /// الطالب المسجل
        /// </summary>
        public virtual Student Student { get; set; }

        /// <summary>
        /// الشعبة المسجل فيها
        /// </summary>
        public virtual Section Section { get; set; }

        /// <summary>
        /// السنة الدراسية
        /// </summary>
        public virtual AcademicYear AcademicYear { get; set; }

        /// <summary>
        /// امتحانات الطالب في هذا التسجيل
        /// </summary>
        public virtual ICollection<StudentExam> StudentExams { get; set; }
    }
}
