using System;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Fees
{
    /// <summary>
    /// كيان الدفعة - يمثل دفعة واحدة من الرسوم
    /// </summary>
    public class Payment : EntityBase
    {
        /// <summary>
        /// معرف رسوم الطالب - Foreign Key
        /// </summary>
        [Required]
        public long StudentFeeId { get; set; }

        /// <summary>
        /// تاريخ الدفع
        /// </summary>
        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// المبلغ المدفوع
        /// </summary>
        [Required]
        public decimal AmountPaid { get; set; }

        /// <summary>
        /// طريقة الدفع (نقدي، بطاقة، تحويل بنكي)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; }

        /// <summary>
        /// رقم المعاملة/المرجع
        /// </summary>
        [MaxLength(100)]
        public string TransactionReference { get; set; }

        /// <summary>
        /// رقم الإيصال
        /// </summary>
        [MaxLength(50)]
        public string ReceiptNumber { get; set; }

        /// <summary>
        /// ملاحظات إضافية
        /// </summary>
        [MaxLength(500)]
        public string Remarks { get; set; }

        // Navigation Properties

        /// <summary>
        /// رسوم الطالب المرتبطة
        /// </summary>
        public virtual StudentFee StudentFee { get; set; }
    }
}
