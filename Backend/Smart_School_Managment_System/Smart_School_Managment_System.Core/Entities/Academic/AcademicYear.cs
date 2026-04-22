using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Exams;
using Smart_School_Managment_System.Core.Entities.Fees;
using Smart_School_Managment_System.Core.Entities.Students;
using TimetableNS = Smart_School_Managment_System.Core.Entities.Timetable;

namespace Smart_School_Managment_System.Core.Entities.Academic
{
    /// <summary>
    /// كيان السنة الدراسية - يمثل سنة دراسية كاملة
    /// </summary>
    public class AcademicYear : EntityBase
    {
        /// <summary>
        /// اسم السنة الدراسية (مثال: "2024-2025")
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string YearName { get; set; }

        /// <summary>
        /// تاريخ بداية السنة الدراسية
        /// </summary>
        [Required]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// تاريخ نهاية السنة الدراسية
        /// </summary>
        [Required]
        public DateTime EndDate { get; set; }

        /// <summary>
        /// هل هذه هي السنة الدراسية الحالية؟
        /// </summary>
        public bool IsCurrent { get; set; } = false;

        // Navigation Properties

        /// <summary>
        /// تسجيلات الطلاب في هذه السنة
        /// </summary>
        public virtual ICollection<Enrollment> Enrollments { get; set; }

        /// <summary>
        /// الامتحانات في هذه السنة
        /// </summary>
        public virtual ICollection<Exam> Exams { get; set; }

        /// <summary>
        /// الجداول الدراسية لهذه السنة
        /// </summary>
        public virtual ICollection<TimetableNS.Timetable> Timetables { get; set; }

        /// <summary>
        /// رسوم الطلاب لهذه السنة
        /// </summary>
        public virtual ICollection<StudentFee> StudentFees { get; set; }
    }
}
