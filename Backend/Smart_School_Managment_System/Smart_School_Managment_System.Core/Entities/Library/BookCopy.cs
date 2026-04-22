using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Enums;

namespace Smart_School_Managment_System.Core.Entities.Library
{
    /// <summary>
    /// كيان نسخة الكتاب - يمثل نسخة فيزيائية من الكتاب
    /// </summary>
    public class BookCopy : EntityBase
    {
        /// <summary>
        /// معرف الكتاب - Foreign Key
        /// </summary>
        [Required]
        public long BookId { get; set; }

        /// <summary>
        /// رقم النسخة الفريد
        /// Unique Copy Number
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string CopyNumber { get; set; }

        /// <summary>
        /// حالة النسخة (متاح، معار، مفقود، تالف)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Available";

        /// <summary>
        /// الحالة الفيزيائية للنسخة
        /// Physical Condition of the copy
        /// </summary>
        [Required]
        public BookCondition Condition { get; set; } = BookCondition.Good;

        /// <summary>
        /// تاريخ الحصول على النسخة
        /// </summary>
        [Required]
        public DateTime AcquisitionDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// تاريخ الشراء
        /// Purchase Date
        /// </summary>
        public DateTime? PurchaseDate { get; set; }

        /// <summary>
        /// سعر الشراء
        /// Purchase Price
        /// </summary>
        public decimal? PurchasePrice { get; set; }

        // Navigation Properties

        /// <summary>
        /// الكتاب المرتبط
        /// </summary>
        public virtual Book Book { get; set; }

        /// <summary>
        /// سجلات الاستعارة لهذه النسخة
        /// </summary>
        public virtual ICollection<Loan> Loans { get; set; }
    }
}
