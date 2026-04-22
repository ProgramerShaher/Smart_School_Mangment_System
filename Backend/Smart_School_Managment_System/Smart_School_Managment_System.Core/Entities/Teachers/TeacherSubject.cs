using System;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Academic;

namespace Smart_School_Managment_System.Core.Entities.Teachers
{
    /// <summary>
    /// كيان ربط المعلم بالمادة - Many-to-Many Join Table
    /// </summary>
    public class TeacherSubject : EntityBase
    {
        /// <summary>
        /// معرف المعلم - Foreign Key
        /// </summary>
        [Required]
        public long TeacherId { get; set; }

        /// <summary>
        /// معرف المادة - Foreign Key
        /// </summary>
        [Required]
        public long SubjectId { get; set; }

        /// <summary>
        /// تاريخ تعيين المعلم للمادة
        /// </summary>
        [Required]
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// هل المعلم هو المدرس الأساسي لهذه المادة؟
        /// </summary>
        public bool IsPrimary { get; set; } = true;

        // Navigation Properties

        /// <summary>
        /// المعلم المرتبط
        /// </summary>
        public virtual Teacher Teacher { get; set; }

        /// <summary>
        /// المادة المرتبطة
        /// </summary>
        public virtual Subject Subject { get; set; }
    }
}
