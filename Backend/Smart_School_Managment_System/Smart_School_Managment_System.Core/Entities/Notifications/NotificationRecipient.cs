using System;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Security;

namespace Smart_School_Managment_System.Core.Entities.Notifications
{
    /// <summary>
    /// كيان مستلم الإشعار - محسّن بإضافة RecipientType
    /// </summary>
    public class NotificationRecipient : EntityBase
    {
        /// <summary>
        /// معرف الإشعار - Foreign Key
        /// </summary>
        [Required]
        public long NotificationId { get; set; }

        /// <summary>
        /// معرف المستخدم المستلم - Foreign Key
        /// </summary>
        [Required]
        public long UserId { get; set; }

        /// <summary>
        /// هل تم قراءة الإشعار؟
        /// </summary>
        public bool IsRead { get; set; } = false;

        /// <summary>
        /// تاريخ القراءة
        /// </summary>
        public DateTime? ReadDate { get; set; }

        /// <summary>
        /// نوع المستلم (طالب، معلم، ولي أمر، موظف) - تحسين مقترح
        /// </summary>
        [MaxLength(50)]
        public string RecipientType { get; set; }

        // Navigation Properties

        /// <summary>
        /// الإشعار المرتبط
        /// </summary>
        public virtual Notification Notification { get; set; }

        /// <summary>
        /// المستخدم المستلم
        /// </summary>
        public virtual User User { get; set; }
    }
}
