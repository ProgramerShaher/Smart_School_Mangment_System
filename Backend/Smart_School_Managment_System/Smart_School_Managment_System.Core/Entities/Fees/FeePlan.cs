using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Fees
{
    /// <summary>
    /// خطة الرسوم المالية - Fee Plan
    /// تستخدم لتجميع مجموعة من الرسوم وتطبيقها على الطلاب
    /// مثال: خطة رسوم الصف الأول 2026، خطة رسوم الباص، إلخ
    /// </summary>
    public class FeePlan : EntityBase
    {
        /// <summary>
        /// اسم الخطة المالية
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string PlanName { get; set; }

        /// <summary>
        /// وصف الخطة
        /// </summary>
        [MaxLength(500)]
        public string Description { get; set; }

        /// <summary>
        /// السنة الدراسية المرتبطة بهذه الخطة (اختياري - يمكن أن تكون عامة)
        /// </summary>
        public long? AcademicYearId { get; set; }

        /// <summary>
        /// المجموع الكلي المتوقع للرسوم في هذه الخطة (للعرض فقط)
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// أنواع الرسوم المشمولة في هذه الخطة (علاقة كثير لكثير)
        /// </summary>
        public virtual ICollection<FeeType> FeeTypes { get; set; }
    }
}
