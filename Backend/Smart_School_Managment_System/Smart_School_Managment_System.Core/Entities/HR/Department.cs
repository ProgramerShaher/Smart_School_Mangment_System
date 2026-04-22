using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.HR
{
    /// <summary>
    /// كيان القسم - يمثل قسم إداري في المدرسة
    /// </summary>
    public class Department : EntityBase
    {
        /// <summary>
        /// اسم القسم (الموارد البشرية، المالية، الشؤون الإدارية، ...)
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string DepartmentName { get; set; }

        /// <summary>
        /// وصف القسم ومسؤولياته
        /// </summary>
        [MaxLength(500)]
        public string Description { get; set; }

        /// <summary>
        /// معرف مدير القسم (اختياري)
        /// </summary>
        public long? ManagerId { get; set; }

        // Navigation Properties

        /// <summary>
        /// الموظفون التابعون لهذا القسم
        /// </summary>
        public virtual ICollection<Employee> Employees { get; set; }
    }
}
