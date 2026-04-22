using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Academic
{
    /// <summary>
    /// كيان المرحلة الدراسية (Grade Level)
    /// مثال: الصف الأول، الصف الثاني، إلخ
    /// </summary>
    public class Grade : EntityBase
    {
        /// <summary>
        /// اسم المرحلة (مثال: "الصف الأول", "Grade 1")
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string GradeName { get; set; }

        /// <summary>
        /// رقم المرحلة (1, 2, 3, ...)
        /// </summary>
        [Required]
        public int GradeLevel { get; set; }

        /// <summary>
        /// وصف المرحلة الدراسية
        /// </summary>
        [MaxLength(500)]
        public string Description { get; set; }

        // Navigation Properties

        /// <summary>
        /// الصفوف التابعة لهذه المرحلة
        /// </summary>
        public virtual ICollection<Stream> Stream { get; set; }
    }
}
