using MediatR;
using Smart_School_Managment_System.Application.DTOs.Communication;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Communication
{
    // ================== NOTIFICATION QUERIES ==================

    /// <summary>
    /// استعلام جلب إشعارات المستخدم الحالي
    /// </summary>
    public class GetUserNotificationsQuery : IRequest<List<NotificationDto>>
    {
        public bool UnreadOnly { get; set; } = false;
    }

    /// <summary>
    /// استعلام جلب عدد الإشعارات غير المقروءة
    /// </summary>
    public class GetUnreadNotificationsCountQuery : IRequest<int>
    {
    }

    // ================== MESSAGE QUERIES ==================

    /// <summary>
    /// استعلام جلب رسائل المستخدم (صندوق الوارد)
    /// </summary>
    public class GetUserInboxQuery : IRequest<List<MessageDto>>
    {
    }

    /// <summary>
    /// استعلام جلب الرسائل المرسلة
    /// </summary>
    public class GetUserSentMessagesQuery : IRequest<List<MessageDto>>
    {
    }

    /// <summary>
    /// استعلام جلب تفاصيل رسالة
    /// </summary>
    public class GetMessageDetailsQuery : IRequest<MessageDto>
    {
        public long MessageId { get; set; }
    }
}
