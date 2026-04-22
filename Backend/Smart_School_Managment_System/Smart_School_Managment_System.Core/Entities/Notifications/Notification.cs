using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Security;

namespace Smart_School_Managment_System.Core.Entities.Notifications
{
    /// <summary>
    /// كيان الإشعار - محسّن بإضافة TargetAudience
    /// </summary>
    public class Notification : EntityBase
    {
        /// <summary>
        /// عنوان الإشعار
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        /// <summary>
        /// نص الرسالة
        /// </summary>
        [Required]
        [MaxLength(2000)]
        public string Message { get; set; }

        /// <summary>
        /// نوع الإشعار (معلومة، تحذير، تنبيه، إعلان)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string NotificationType { get; set; }

        /// <summary>
        /// الجمهور المستهدف (طلاب، معلمون، أولياء أمور، موظفون، الكل) - تحسين مقترح
        /// </summary>
        [MaxLength(50)]
        public string TargetAudience { get; set; }

        /// <summary>
        /// تاريخ الإرسال
        /// </summary>
        [Required]
        public DateTime SentDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// معرف المرسل - Foreign Key
        /// </summary>
        [Required]
        public long SentBy { get; set; }

        /// <summary>
        /// الأولوية (منخفض، متوسط، عالي، عاجل)
        /// </summary>
        [MaxLength(50)]
        public string Priority { get; set; } = "Medium";

        // Navigation Properties

        /// <summary>
        /// المستخدم المرسل
        /// </summary>
        public virtual User SentByUser { get; set; }

        /// <summary>
        /// المستلمون
        /// </summary>
        public virtual ICollection<NotificationRecipient> NotificationRecipients { get; set; }
    }
}
