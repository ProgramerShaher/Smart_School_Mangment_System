using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Academic;

namespace Smart_School_Managment_System.Core.Entities.Exams
{
    /// <summary>
    /// كيان الامتحان (ExamSetup) - يمثل إعداد امتحان لمادة وصف معين
    /// يربط الامتحان بالمادة، الصف، الفصل الدراسي، والسنة الدراسية
    /// </summary>
    public class Exam : EntityBase
    {
        /// <summary>
        /// اسم الامتحان (مثال: "امتحان نصف السنة - رياضيات - الصف الأول")
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string ExamName { get; set; }

        /// <summary>
        /// معرف نوع الامتحان - Foreign Key
        /// </summary>
        [Required]
        public long ExamTypeId { get; set; }

        /// <summary>
        /// معرف المادة - Foreign Key
        /// </summary>
        [Required]
        public long SubjectId { get; set; }

        /// <summary>
        /// معرف الصف الدراسي - Foreign Key
        /// </summary>
        [Required]
        public long GradeId { get; set; }

        /// <summary>
        /// معرف السنة الدراسية - Foreign Key
        /// </summary>
        [Required]
        public long AcademicYearId { get; set; }

        /// <summary>
        /// الفصل الدراسي (1 = الأول، 2 = الثاني)
        /// </summary>
        [Required]
        public int Term { get; set; }

        /// <summary>
        /// النهاية العظمى (أقصى درجة)
        /// </summary>
        [Required]
        public decimal MaxGrade { get; set; }

        /// <summary>
        /// النهاية الصغرى (درجة النجاح)
        /// </summary>
        [Required]
        public decimal MinGrade { get; set; }

        /// <summary>
        /// مدة الامتحان بالدقائق
        /// </summary>
        public int DurationMinutes { get; set; }

        /// <summary>
        /// تاريخ الامتحان
        /// </summary>
        public DateTime? ExamDate { get; set; }

        /// <summary>
        /// تعليمات الامتحان
        /// </summary>
        [MaxLength(1000)]
        public string Instructions { get; set; }

        // Navigation Properties

        /// <summary>
        /// نوع الامتحان
        /// </summary>
        public virtual ExamType ExamType { get; set; }

        /// <summary>
        /// المادة المرتبطة
        /// </summary>
        public virtual Subject Subject { get; set; }

        /// <summary>
        /// الصف الدراسي المرتبط
        /// </summary>
        public virtual Grade Grade { get; set; }

        /// <summary>
        /// السنة الدراسية المرتبطة
        /// </summary>
        public virtual AcademicYear AcademicYear { get; set; }

        /// <summary>
        /// جداول الامتحانات (مواعيد الامتحانات)
        /// </summary>
        public virtual ICollection<ExamSchedule> ExamSchedules { get; set; }

        /// <summary>
        /// تسجيلات الطلاب في هذا الامتحان
        /// </summary>
        public virtual ICollection<StudentExam> StudentExams { get; set; }
    }
}
