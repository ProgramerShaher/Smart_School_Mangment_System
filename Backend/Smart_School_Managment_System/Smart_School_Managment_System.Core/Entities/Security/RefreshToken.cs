using System;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Security
{
    /// <summary>
    /// كيان رمز التحديث - Refresh Token
    /// يُستخدم للحفاظ على جلسة المستخدم نشطة دون الحاجة لإدخال كلمة المرور بشكل متكرر
    /// يُخزن في قاعدة البيانات لأغراض الأمان والتحكم
    /// </summary>
    public class RefreshToken : EntityBase
    {
        /// <summary>
        /// الرمز الفريد (GUID) - يُستخدم للتحقق من صحة الطلب
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string Token { get; set; }

        /// <summary>
        /// معرف المستخدم المالك للرمز - Foreign Key
        /// </summary>
        [Required]
        public long UserId { get; set; }

        /// <summary>
        /// تاريخ انتهاء صلاحية الرمز
        /// عادةً 7 أيام من تاريخ الإنشاء
        /// </summary>
        [Required]
        public DateTime ExpiryDate { get; set; }

        /// <summary>
        /// حالة إبطال الرمز - لتسجيل الخروج أو الأمان
        /// true = تم إبطاله ولا يمكن استخدامه
        /// </summary>
        [Required]
        public bool IsRevoked { get; set; } = false;

        /// <summary>
        /// تاريخ إبطال الرمز (إن وُجد)
        /// </summary>
        public DateTime? RevokedDate { get; set; }

        /// <summary>
        /// عنوان IP الذي أنشأ الرمز - لأغراض الأمان والتدقيق
        /// </summary>
        [MaxLength(50)]
        public string CreatedByIp { get; set; }

        /// <summary>
        /// عنوان IP الذي أبطل الرمز (إن وُجد)
        /// </summary>
        [MaxLength(50)]
        public string? RevokedByIp { get; set; }

        /// <summary>
        /// سبب إبطال الرمز
        /// </summary>
        [MaxLength(250)]
        public string? ReasonRevoked { get; set; }

        /// <summary>
        /// الرمز الذي حل محل هذا الرمز (Token Rotation)
        /// عند استخدام Refresh Token، يتم إنشاء رمز جديد وإبطال القديم
        /// </summary>
        [MaxLength(500)]
        public string? ReplacedByToken { get; set; }

        // Navigation Properties

        /// <summary>
        /// المستخدم المالك للرمز
        /// </summary>
        public virtual User User { get; set; }

        // Helper Properties

        /// <summary>
        /// هل الرمز نشط؟ (غير منتهي الصلاحية وغير مُبطل)
        /// </summary>
        public bool IsActive => !IsRevoked && DateTime.UtcNow < ExpiryDate;

        /// <summary>
        /// هل الرمز منتهي الصلاحية؟
        /// </summary>
        public bool IsExpired => DateTime.UtcNow >= ExpiryDate;
    }
}
