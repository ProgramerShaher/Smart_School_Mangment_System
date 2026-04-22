using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Students
{
    /// <summary>
    /// كيان ربط الطالب بولي الأمر - Many-to-Many Join Table
    /// يربط Student مع Parent
    /// </summary>
    public class StudentParent : EntityBase
    {
        /// <summary>
        /// معرف الطالب - Foreign Key
        /// </summary>
        [Required]
        public long StudentId { get; set; }

        /// <summary>
        /// معرف ولي الأمر - Foreign Key
        /// </summary>
        [Required]
        public long ParentId { get; set; }

        /// <summary>
        /// هل هذا ولي الأمر هو جهة الاتصال الأساسية؟
        /// </summary>
        public bool IsPrimaryContact { get; set; } = false;

        /// <summary>
        /// هل يتم الاتصال به في حالات الطوارئ؟
        /// </summary>
        public bool IsEmergencyContact { get; set; } = false;

        // Navigation Properties

        /// <summary>
        /// الطالب المرتبط
        /// </summary>
        public virtual Student Student { get; set; }

        /// <summary>
        /// ولي الأمر المرتبط
        /// </summary>
        public virtual Parent Parent { get; set; }
    }
}
