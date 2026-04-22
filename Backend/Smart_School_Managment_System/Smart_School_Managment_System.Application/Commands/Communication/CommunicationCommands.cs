using MediatR;
using Smart_School_Managment_System.Application.DTOs.Communication;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Commands.Communication
{
    // ================== NOTIFICATION COMMANDS ==================

    /// <summary>
    /// أمر إرسال إشعار جديد
    /// </summary>
    public class SendNotificationCommand : IRequest<NotificationDto>
    {
        /// <summary>
        /// العنوان
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// نص الإشعار
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// معرف المستخدم المستقبل (اختياري)
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// نوع الإشعار
        /// </summary>
        public string Type { get; set; }
    }

    /// <summary>
    /// أمر تحديد إشعار كمقروء
    /// </summary>
    public class MarkNotificationAsReadCommand : IRequest<bool>
    {
        public long NotificationId { get; set; }
    }

    // ================== MESSAGE COMMANDS ==================

    /// <summary>
    /// أمر إرسال رسالة خاصة
    /// </summary>
    public class SendMessageCommand : IRequest<MessageDto>
    {
        // SenderId will be taken from CurrentUser in Handler
        
        /// <summary>
        /// معرف المستقبل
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
        /// للرد على رسالة سابقة
        /// </summary>
        public long? ParentMessageId { get; set; }
    }

    /// <summary>
    /// أمر تحديد رسالة كمقروءة
    /// </summary>
    public class MarkMessageAsReadCommand : IRequest<bool>
    {
        public long MessageId { get; set; }
    }
}
