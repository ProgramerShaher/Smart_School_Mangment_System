using System;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Enums;

namespace Smart_School_Managment_System.Core.Entities.Library
{
    /// <summary>
    /// كيان الاستعارة - يمثل استعارة كتاب من المكتبة
    /// </summary>
    public class Loan : EntityBase
    {
        /// <summary>
        /// معرف نسخة الكتاب - Foreign Key
        /// </summary>
        [Required]
        public long BookCopyId { get; set; }

        /// <summary>
        /// معرف الطالب - Foreign Key
        /// </summary>
        [Required]
        public long StudentId { get; set; }

        /// <summary>
        /// تاريخ الاستعارة
        /// </summary>
        [Required]
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// تاريخ الاستحقاق (موعد الإرجاع) - 14 يوم من تاريخ الاستعارة
        /// </summary>
        [Required]
        public DateTime DueDate { get; set; }

        /// <summary>
        /// تاريخ الإرجاع الفعلي
        /// </summary>
        public DateTime? ReturnDate { get; set; }

        /// <summary>
        /// حالة الاستعارة
        /// Loan Status (Active, Returned, Overdue, Lost, Damaged)
        /// </summary>
        [Required]
        public LoanStatus Status { get; set; } = LoanStatus.Active;

        /// <summary>
        /// مبلغ الغرامة (1 ريال/يوم بعد تاريخ الاستحقاق)
        /// Fine Amount (1 SAR per day after due date)
        /// </summary>
        public decimal FineAmount { get; set; } = 0;

        /// <summary>
        /// هل تم دفع الغرامة؟
        /// Is Fine Paid?
        /// </summary>
        public bool FinePaid { get; set; } = false;

        /// <summary>
        /// حالة الكتاب عند الإرجاع
        /// Book condition upon return
        /// </summary>
        [MaxLength(200)]
        public string? ReturnCondition { get; set; }

        /// <summary>
        /// ملاحظات إضافية
        /// </summary>
        [MaxLength(500)]
        public string? Remarks { get; set; }

        // Navigation Properties

        /// <summary>
        /// نسخة الكتاب المرتبطة
        /// </summary>
        public virtual BookCopy BookCopy { get; set; }

        /// <summary>
        /// الطالب المرتبط
        /// </summary>
        public virtual Student Student { get; set; }
    }
}
