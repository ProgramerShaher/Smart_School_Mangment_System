using System;

namespace Smart_School_Managment_System.Application.DTOs.Communication
{
    // ================== NOTIFICATION DTOs ==================

    /// <summary>
    /// تفاصيل الإشعار
    /// </summary>
    public class NotificationDto
    {
        public long Id { get; set; }

        /// <summary>
        /// العنوان
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// نص الرسالة
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// هل تمت قراءتها؟
        /// </summary>
        public bool IsRead { get; set; }

        /// <summary>
        /// نوع الإشعار
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// تاريخ الإنشاء
        /// </summary>
        public DateTime CreatedAt { get; set; }
        
        /// <summary>
        /// وقت القراءة
        /// </summary>
        public DateTime? ReadAt { get; set; }

        /// <summary>
        /// معرف المستخدم المستلم (إن وجد)
        /// </summary>
        public long? UserId { get; set; }
    }

    /// <summary>
    /// بيانات إنشاء إشعار جديد
    /// </summary>
    public class CreateNotificationDto
    {
        /// <summary>
        /// العنوان
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// نص الرسالة
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// المستخدم المستلم (اختياري - للعام)
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// النوع
        /// </summary>
        public string Type { get; set; }
    }


    // ================== MESSAGE DTOs ==================

    /// <summary>
    /// تفاصيل الرسالة
    /// </summary>
    public class MessageDto
    {
        public long Id { get; set; }

        /// <summary>
        /// معرف المرسل
        /// </summary>
        public long SenderId { get; set; }

        /// <summary>
        /// اسم المرسل
        /// </summary>
        public string SenderName { get; set; }

        /// <summary>
        /// معرف المستقبل
        /// </summary>
        public long ReceiverId { get; set; }

        /// <summary>
        /// اسم المستقبل
        /// </summary>
        public string ReceiverName { get; set; }

        /// <summary>
        /// الموضوع
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// المحتوى
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// هل قرأت؟
        /// </summary>
        public bool IsRead { get; set; }

        /// <summary>
        /// وقت الإرسال
        /// </summary>
        public DateTime SentAt { get; set; }

        /// <summary>
        /// معرف الرسالة الأصلية
        /// </summary>
        public long? ParentMessageId { get; set; }
    }

    /// <summary>
    /// بيانات إرسال رسالة
    /// </summary>
    public class SendMessageDto
    {
        /// <summary>
        /// مستقبل الرسالة
        /// </summary>
        public long ReceiverId { get; set; }

        /// <summary>
        /// الموضوع
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// المحتوى
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// رسالة أصلية (للرد)
        /// </summary>
        public long? ParentMessageId { get; set; }
    }
}
