using System;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.HR
{
    /// <summary>
    /// كيان الراتب - يحدد هيكل راتب الموظف
    /// </summary>
    public class Salary : EntityBase
    {
        /// <summary>
        /// معرف الموظف - Foreign Key
        /// </summary>
        [Required]
        public long EmployeeId { get; set; }

        /// <summary>
        /// الراتب الأساسي
        /// </summary>
        [Required]
        public decimal BasicSalary { get; set; }

        /// <summary>
        /// البدلات (سكن، نقل، ...)
        /// </summary>
        public decimal Allowances { get; set; } = 0;

        /// <summary>
        /// الاستقطاعات (تأمينات، ضرائب، ...)
        /// </summary>
        public decimal Deductions { get; set; } = 0;

        /// <summary>
        /// الراتب الصافي
        /// </summary>
        [Required]
        public decimal NetSalary { get; set; }

        /// <summary>
        /// تاريخ بداية سريان هذا الراتب
        /// </summary>
        [Required]
        public DateTime EffectiveFrom { get; set; }

        /// <summary>
        /// تاريخ نهاية سريان هذا الراتب
        /// </summary>
        public DateTime? EffectiveTo { get; set; }

        // Navigation Properties

        /// <summary>
        /// الموظف المرتبط
        /// </summary>
        public virtual Employee Employee { get; set; }
    }
}
