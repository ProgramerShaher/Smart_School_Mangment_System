using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Students;

namespace Smart_School_Managment_System.Core.Entities.Exams
{
    /// <summary>
    /// كيان تسجيل الطالب في الامتحان
    /// </summary>
    public class StudentExam : EntityBase
    {
        /// <summary>
        /// معرف الطالب - Foreign Key
        /// </summary>
        [Required]
        public long StudentId { get; set; }

        /// <summary>
        /// معرف الامتحان - Foreign Key
        /// </summary>
        [Required]
        public long ExamId { get; set; }

        /// <summary>
        /// معرف التسجيل الدراسي - Foreign Key
        /// </summary>
        [Required]
        public long EnrollmentId { get; set; }

        /// <summary>
        /// تاريخ تسجيل الطالب في الامتحان
        /// </summary>
        [Required]
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// حالة الطالب (مسجل، حضر، غائب)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Registered";

        // Navigation Properties

        /// <summary>
        /// الطالب المرتبط
        /// </summary>
        public virtual Student Student { get; set; }

        /// <summary>
        /// الامتحان المرتبط
        /// </summary>
        public virtual Exam Exam { get; set; }

        /// <summary>
        /// التسجيل الدراسي المرتبط
        /// </summary>
        public virtual Enrollment Enrollment { get; set; }

        /// <summary>
        /// نتائج الامتحانات للطالب
        /// </summary>
        public virtual ICollection<ExamResult> ExamResults { get; set; }
    }
}
