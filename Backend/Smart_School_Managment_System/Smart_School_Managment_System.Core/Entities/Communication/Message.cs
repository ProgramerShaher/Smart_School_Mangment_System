using System;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Security;

namespace Smart_School_Managment_System.Core.Entities.Communication
{
    /// <summary>
    /// كيان الرسالة - يمثل رسالة مباشرة بين مستخدمين
    /// </summary>
    public class Message : EntityBase
    {
        /// <summary>
        /// معرف المرسل
        /// </summary>
        [Required]
        public long SenderId { get; set; }

        /// <summary>
        /// معرف المستقبل
        /// </summary>
        [Required]
        public long ReceiverId { get; set; }

        /// <summary>
        /// موضوع الرسالة
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Subject { get; set; }

        /// <summary>
        /// محتوى الرسالة
        /// </summary>
        [Required]
        public string Content { get; set; }

        /// <summary>
        /// تاريخ القراءة (null إذا لم تقرأ بعد)
        /// </summary>
        public DateTime? ReadAt { get; set; }

        /// <summary>
        /// معرف الرسالة الأصلية (في حالة الردود)
        /// </summary>
        public long? ParentMessageId { get; set; }

        /// <summary>
        /// هل تم حذفها من قبل المرسل؟
        /// </summary>
        public bool SenderDeleted { get; set; } = false;

        /// <summary>
        /// هل تم حذفها من قبل المستقبل؟
        /// </summary>
        public bool ReceiverDeleted { get; set; } = false;

        // Navigation Properties

        /// <summary>
        /// المستخدم المرسل
        /// </summary>
        public virtual User Sender { get; set; }

        /// <summary>
        /// المستخدم المستقبل
        /// </summary>
        public virtual User Receiver { get; set; }

        /// <summary>
        /// الرسالة الأصلية (للردود)
        /// </summary>
        public virtual Message ParentMessage { get; set; }
    }
}
