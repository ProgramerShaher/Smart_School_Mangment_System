using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Exams
{
    /// <summary>
    /// كيان نوع الامتحان - يحدد أنواع الاختبارات المختلفة
    /// مثال: شهري، نصف سنوي، نهائي، أعمال سنة
    /// </summary>
    public class ExamType : EntityBase
    {
        /// <summary>
        /// اسم نوع الامتحان بالإنجليزية
        /// مثال: Monthly, MidTerm, Final, ContinuousAssessment
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string TypeName { get; set; }

        /// <summary>
        /// اسم نوع الامتحان بالعربية
        /// مثال: شهري، نصف سنوي، نهائي، أعمال سنة
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string TypeNameAr { get; set; }

        /// <summary>
        /// الوزن النسبي في الدرجة النهائية (%)
        /// مثال: الشهري 10%، النصفي 30%، النهائي 60%
        /// </summary>
        [Required]
        public int WeightPercentage { get; set; }

        /// <summary>
        /// الوصف التفصيلي لنوع الامتحان
        /// </summary>
        [MaxLength(500)]
        public string Description { get; set; }

        /// <summary>
        /// ترتيب العرض في القوائم
        /// </summary>
        public int DisplayOrder { get; set; }

        // Navigation Properties

        /// <summary>
        /// الامتحانات التي تستخدم هذا النوع
        /// </summary>
        public virtual ICollection<Exam> Exams { get; set; }
    }
}
