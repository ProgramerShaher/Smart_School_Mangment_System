using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Exams;
using Smart_School_Managment_System.Core.Entities.Teachers;
using TimetableNS = Smart_School_Managment_System.Core.Entities.Timetable;

namespace Smart_School_Managment_System.Core.Entities.Academic
{
    /// <summary>
    /// كيان المادة الدراسية
    /// </summary>
    public class Subject : EntityBase
    {
        /// <summary>
        /// اسم المادة (مثال: "الرياضيات", "Mathematics")
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string SubjectName { get; set; }

        /// <summary>
        /// كود المادة (مثال: "MATH101")
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string SubjectCode { get; set; }

        /// <summary>
        /// عدد الساعات المعتمدة
        /// </summary>
        public int Credits { get; set; }

        /// <summary>
        /// وصف المادة ومحتواها
        /// </summary>
        [MaxLength(1000)]
        public string Description { get; set; }

        /// <summary>
        /// هل المادة اختيارية؟
        /// </summary>
        public bool IsOptional { get; set; } = false;

        // Navigation Properties

        /// <summary>
        /// المعلمون المكلفون بتدريس هذه المادة
        /// </summary>
        public virtual ICollection<TeacherSubject> TeacherSubjects { get; set; }

        /// <summary>
        /// الامتحانات الخاصة بهذه المادة
        /// </summary>
        public virtual ICollection<Exam> Exams { get; set; }

        /// <summary>
        /// فترات الجدول الدراسي لهذه المادة
        /// </summary>
        public virtual ICollection<TimetableNS.TimetablePeriod> TimetablePeriods { get; set; }

        /// <summary>
        /// نتائج الامتحانات لهذه المادة
        /// </summary>
        public virtual ICollection<ExamResult> ExamResults { get; set; }
    }
}
