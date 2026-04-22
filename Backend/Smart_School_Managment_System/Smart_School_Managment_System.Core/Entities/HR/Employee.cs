using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.HR
{
    /// <summary>
    /// كيان الموظف (غير التدريسي) - يرث من PersonBase
    /// </summary>
    public class Employee : PersonBase
    {
        /// <summary>
        /// تاريخ التوظيف
        /// </summary>
        [Required]
        public DateTime HireDate { get; set; }

        /// <summary>
        /// المنصب/الوظيفة
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Position { get; set; }

        /// <summary>
        /// معرف القسم - Foreign Key
        /// </summary>
        [Required]
        public long DepartmentId { get; set; }

        /// <summary>
        /// رقم الموظف - فريد
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string EmployeeNumber { get; set; }

        /// <summary>
        /// الرقم الوطني/الهوية
        /// </summary>
        [MaxLength(50)]
        public string NationalId { get; set; }

        /// <summary>
        /// نوع العقد (دوام كامل، دوام جزئي، عقد مؤقت)
        /// </summary>
        [MaxLength(50)]
        public string ContractType { get; set; }

        // Navigation Properties

        /// <summary>
        /// القسم المرتبط
        /// </summary>
        public virtual Department Department { get; set; }

        /// <summary>
        /// سجلات الرواتب
        /// </summary>
        public virtual ICollection<Salary> Salaries { get; set; }

        /// <summary>
        /// كشوف الرواتب الشهرية
        /// </summary>
        public virtual ICollection<Payroll> Payrolls { get; set; }

        /// <summary>
        /// الإجازات
        /// </summary>
        public virtual ICollection<Leave> Leaves { get; set; }

        /// <summary>
        /// سجلات الحضور
        /// </summary>
        public virtual ICollection<EmployeeAttendance> Attendances { get; set; }
    }
}
