using System;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.HR
{
    /// <summary>
    /// كيان الإجازة - يمثل طلب إجازة للموظف
    /// </summary>
    public class Leave : EntityBase
    {
        /// <summary>
        /// معرف الموظف - Foreign Key
        /// </summary>
        [Required]
        public long EmployeeId { get; set; }

        /// <summary>
        /// نوع الإجازة (سنوية، مرضية، طارئة، بدون راتب)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string LeaveType { get; set; }

        /// <summary>
        /// تاريخ بداية الإجازة
        /// </summary>
        [Required]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// تاريخ نهاية الإجازة
        /// </summary>
        [Required]
        public DateTime EndDate { get; set; }

        /// <summary>
        /// عدد الأيام
        /// </summary>
        [Required]
        public int NumberOfDays { get; set; }

        /// <summary>
        /// سبب الإجازة
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; }

        /// <summary>
        /// حالة الطلب (معلق، موافق عليه، مرفوض)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        /// <summary>
        /// تاريخ الموافقة/الرفض
        /// </summary>
        public DateTime? ApprovalDate { get; set; }

        /// <summary>
        /// معرف من وافق/رفض الطلب
        /// </summary>
        public long? ApprovedBy { get; set; }

        /// <summary>
        /// ملاحظات على الموافقة/الرفض
        /// </summary>
        [MaxLength(500)]
        public string ApprovalNotes { get; set; }

        // Navigation Properties

        /// <summary>
        /// الموظف المرتبط
        /// </summary>
        public virtual Employee Employee { get; set; }
    }
}
