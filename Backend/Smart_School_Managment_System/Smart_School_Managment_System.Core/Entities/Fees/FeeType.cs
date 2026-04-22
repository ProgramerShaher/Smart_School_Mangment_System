using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Fees
{
    /// <summary>
    /// كيان نوع الرسوم - يحدد أنواع الرسوم المختلفة
    /// </summary>
    public class FeeType : EntityBase
    {
        /// <summary>
        /// اسم نوع الرسوم (رسوم دراسية، رسوم نقل، رسوم كتب، ...)
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string FeeTypeName { get; set; }

        /// <summary>
        /// وصف نوع الرسوم
        /// </summary>
        [MaxLength(500)]
        public string Description { get; set; }

        /// <summary>
        /// المبلغ الافتراضي
        /// </summary>
        [Required]
        public decimal Amount { get; set; }

        /// <summary>
        /// تكرار الرسوم (شهري، ربع سنوي، سنوي، مرة واحدة)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Frequency { get; set; }

        /// <summary>
        /// هل الرسوم إلزامية؟
        /// </summary>
        public bool IsMandatory { get; set; } = true;

        // Navigation Properties

        /// <summary>
        /// رسوم الطلاب من هذا النوع
        /// </summary>
        /// <summary>
        /// رسوم الطلاب من هذا النوع
        /// </summary>
        public virtual ICollection<StudentFee> StudentFees { get; set; }

        /// <summary>
        /// معرف خطة الرسوم (اختياري)
        /// </summary>
        public long? FeePlanId { get; set; }

        /// <summary>
        /// خطة الرسوم المرتبطة
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public virtual FeePlan FeePlan { get; set; }
    }
}
