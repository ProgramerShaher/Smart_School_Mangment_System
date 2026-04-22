using System;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.HR
{
    /// <summary>
    /// كيان كشف الراتب الشهري
    /// </summary>
    public class Payroll : EntityBase
    {
        /// <summary>
        /// معرف الموظف - Foreign Key
        /// </summary>
        [Required]
        public long EmployeeId { get; set; }

        /// <summary>
        /// الشهر (1-12)
        /// </summary>
        [Required]
        public int Month { get; set; }

        /// <summary>
        /// السنة
        /// </summary>
        [Required]
        public int Year { get; set; }

        /// <summary>
        /// الراتب الإجمالي
        /// </summary>
        [Required]
        public decimal GrossSalary { get; set; }

        /// <summary>
        /// الاستقطاعات
        /// </summary>
        public decimal Deductions { get; set; } = 0;

        /// <summary>
        /// الراتب الصافي
        /// </summary>
        [Required]
        public decimal NetSalary { get; set; }

        /// <summary>
        /// تاريخ الدفع
        /// </summary>
        [Required]
        public DateTime PaymentDate { get; set; }

        /// <summary>
        /// حالة الدفع (معلق، مدفوع)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        /// <summary>
        /// طريقة الدفع
        /// </summary>
        [MaxLength(50)]
        public string PaymentMethod { get; set; }

        // Navigation Properties

        /// <summary>
        /// الموظف المرتبط
        /// </summary>
        public virtual Employee Employee { get; set; }
    }
}
