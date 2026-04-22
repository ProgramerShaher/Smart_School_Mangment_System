using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Students;

namespace Smart_School_Managment_System.Core.Entities.Fees
{
    /// <summary>
    /// كيان رسوم الطالب - محسّن بإضافة IsPaid و PaidDate
    /// </summary>
    public class StudentFee : EntityBase
    {
        /// <summary>
        /// معرف الطالب - Foreign Key
        /// </summary>
        [Required]
        public long StudentId { get; set; }

        /// <summary>
        /// معرف نوع الرسوم - Foreign Key
        /// </summary>
        [Required]
        public long FeeTypeId { get; set; }

        /// <summary>
        /// معرف السنة الدراسية - Foreign Key
        /// </summary>
        [Required]
        public long AcademicYearId { get; set; }

        /// <summary>
        /// المبلغ الأصلي
        /// </summary>
        [Required]
        public decimal Amount { get; set; }

        /// <summary>
        /// الخصم (إن وجد)
        /// </summary>
        public decimal Discount { get; set; } = 0;

        /// <summary>
        /// المبلغ الصافي بعد الخصم
        /// </summary>
        [Required]
        public decimal NetAmount { get; set; }

        /// <summary>
        /// المبلغ المدفوع
        /// </summary>
        public decimal PaidAmount { get; set; } = 0;

        /// <summary>
        /// المبلغ المتبقي
        /// </summary>
        public decimal RemainingAmount { get; set; }

        /// <summary>
        /// تاريخ الاستحقاق
        /// </summary>
        [Required]
        public DateTime DueDate { get; set; }

        /// <summary>
        /// حالة الدفع (معلق، جزئي، مدفوع، متأخر)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        /// <summary>
        /// هل تم الدفع كاملاً؟ - تحسين مقترح
        /// </summary>
        public bool IsPaid { get; set; } = false;

        /// <summary>
        /// تاريخ الدفع الكامل - تحسين مقترح
        /// </summary>
        public DateTime? PaidDate { get; set; }

        // Navigation Properties

        /// <summary>
        /// الطالب المرتبط
        /// </summary>
        public virtual Student Student { get; set; }

        /// <summary>
        /// نوع الرسوم المرتبط
        /// </summary>
        public virtual FeeType FeeType { get; set; }

        /// <summary>
        /// السنة الدراسية المرتبطة
        /// </summary>
        public virtual AcademicYear AcademicYear { get; set; }

        /// <summary>
        /// الدفعات المسددة
        /// </summary>
        public virtual ICollection<Payment> Payments { get; set; }
    }
}
