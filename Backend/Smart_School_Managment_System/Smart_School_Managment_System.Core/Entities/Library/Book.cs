using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Library
{
    /// <summary>
    /// كيان الكتاب - يمثل كتاب في المكتبة
    /// </summary>
    public class Book : EntityBase
    {
        /// <summary>
        /// عنوان الكتاب
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        /// <summary>
        /// المؤلف
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Author { get; set; }

        /// <summary>
        /// الرقم الدولي المعياري للكتاب (ISBN)
        /// </summary>
        [MaxLength(20)]
        public string ISBN { get; set; }

        /// <summary>
        /// الناشر
        /// </summary>
        [MaxLength(100)]
        public string Publisher { get; set; }

        /// <summary>
        /// سنة النشر
        /// </summary>
        public int PublicationYear { get; set; }

        /// <summary>
        /// التصنيف/الفئة
        /// </summary>
        [MaxLength(100)]
        public string Category { get; set; }

        /// <summary>
        /// وصف الكتاب
        /// </summary>
        [MaxLength(1000)]
        public string Description { get; set; }

        /// <summary>
        /// إجمالي عدد النسخ
        /// </summary>
        public int TotalCopies { get; set; }

        /// <summary>
        /// عدد النسخ المتاحة
        /// </summary>
        public int AvailableCopies { get; set; }

        /// <summary>
        /// موقع الكتاب على الرف
        /// Shelf Location
        /// </summary>
        [MaxLength(50)]
        public string? ShelfLocation { get; set; }

        /// <summary>
        /// لغة الكتاب
        /// Book Language
        /// </summary>
        [MaxLength(50)]
        public string? Language { get; set; } = "Arabic";

        /// <summary>
        /// رقم الطبعة
        /// Edition Number
        /// </summary>
        public int? Edition { get; set; }

        // Navigation Properties

        /// <summary>
        /// نسخ الكتاب الفعلية
        /// </summary>
        public virtual ICollection<BookCopy> BookCopies { get; set; }
    }
}
