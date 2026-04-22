using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Teachers;

namespace Smart_School_Managment_System.Core.Entities.Exams
{
    /// <summary>
    /// كيان نتيجة الامتحان (StudentGrade) - يحتوي على درجة الطالب في مادة معينة
    /// </summary>
    public class ExamResult : EntityBase
    {
        /// <summary>
        /// معرف امتحان الطالب - Foreign Key
        /// </summary>
        [Required]
        public long StudentExamId { get; set; }

        /// <summary>
        /// معرف المادة - Foreign Key
        /// </summary>
        [Required]
        public long SubjectId { get; set; }

        /// <summary>
        /// الدرجة المحصلة
        /// </summary>
        [Required]
        public decimal MarksObtained { get; set; }

        /// <summary>
        /// التقدير (A+, A, B+, B, C, D, F)
        /// </summary>
        [MaxLength(10)]
        public string Grade { get; set; }

        /// <summary>
        /// ملاحظات المعلم
        /// </summary>
        [MaxLength(500)]
        public string Remarks { get; set; }

        /// <summary>
        /// هل نجح الطالب في هذه المادة؟
        /// </summary>
        public bool IsPassed { get; set; }

        /// <summary>
        /// معرف المعلم الذي قام برصد الدرجة - Foreign Key
        /// للـ Audit Trail
        /// </summary>
        public long? TeacherId { get; set; }

        // Navigation Properties

        /// <summary>
        /// امتحان الطالب المرتبط
        /// </summary>
        public virtual StudentExam StudentExam { get; set; }

        /// <summary>
        /// المادة المرتبطة
        /// </summary>
        public virtual Subject Subject { get; set; }

        /// <summary>
        /// المعلم الذي قام برصد الدرجة
        /// </summary>
        public virtual Teacher Teacher { get; set; }
    }
}
