using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.Commands.Communication;
using Smart_School_Managment_System.Application.DTOs.Communication;
using Smart_School_Managment_System.Application.Queries.Communication;
using Smart_School_Managment_System.Core.Entities.Communication;
using Smart_School_Managment_System.Core.Entities.Notifications;
using Smart_School_Managment_System.Core.Interfaces;
using Smart_School_Managment_System.Core.Interfaces.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Communication
{
    /// <summary>
    /// معالجات الأوامر والاستعلامات الخاصة بوحدة التواصل (الإشعارات والرسائل)
    /// </summary>
    public class CommunicationHandlers :
        // Notification Handlers
        IRequestHandler<SendNotificationCommand, NotificationDto>,
        IRequestHandler<MarkNotificationAsReadCommand, bool>,
        IRequestHandler<GetUserNotificationsQuery, List<NotificationDto>>,
        IRequestHandler<GetUnreadNotificationsCountQuery, int>,
        // Message Handlers
        IRequestHandler<SendMessageCommand, MessageDto>,
        IRequestHandler<MarkMessageAsReadCommand, bool>,
        IRequestHandler<GetUserInboxQuery, List<MessageDto>>,
        IRequestHandler<GetUserSentMessagesQuery, List<MessageDto>>,
        IRequestHandler<GetMessageDetailsQuery, MessageDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService; // Need to know who is sending/receiving

        public CommunicationHandlers(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        // ==================== NOTIFICATION HANDLERS ====================

        /// <summary>
        /// معالجة إرسال إشعار جديد
        /// </summary>
        public async Task<NotificationDto> Handle(SendNotificationCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = long.Parse(_currentUserService.UserId ?? "0");

            // Create the Notification (Content)
            var notification = new Smart_School_Managment_System.Core.Entities.Notifications.Notification
            {
                Title = request.Title,
                Message = request.Message,
                NotificationType = request.Type ?? "Info",
                SentBy = currentUserId,
                SentDate = System.DateTime.UtcNow,
                Priority = "Medium"
            };

            await _unitOfWork.Repository<Smart_School_Managment_System.Core.Entities.Notifications.Notification>().AddAsync(notification);
            
            // If specific user targeted, add Recipient
            if (request.UserId.HasValue)
            {
                var recipient = new Smart_School_Managment_System.Core.Entities.Notifications.NotificationRecipient
                {
                    Notification = notification,
                    UserId = request.UserId.Value,
                    IsRead = false
                };
                await _unitOfWork.Repository<Smart_School_Managment_System.Core.Entities.Notifications.NotificationRecipient>().AddAsync(recipient);
            }
            // If global (no UserId), logic depends on system requirements (e.g. broadcast to all).
            // For now, if no userId is provided, we might assume it's just recorded without recipients or we need a loop.
            // Leaving it as-is for now (single recipient focus based on Command).

            await _unitOfWork.SaveChangesAsync();
            
            return _mapper.Map<NotificationDto>(notification); 
            // Note: Mapper needs to support this structure or manually map
        }

        /// <summary>
        /// معالجة تحديد الإشعار كمقروء
        /// </summary>
        public async Task<bool> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = long.Parse(_currentUserService.UserId ?? "0");

            // Find the Recipient record for this user and notification
            // Since Repository is generic, we might need a custom query or strict Specification. 
            // Assuming we can GetAll and filter for now (not efficient but functional for verification).
            // BETTER: Use Specification Pattern if available.
            
            var allRecipients = await _unitOfWork.Repository<Smart_School_Managment_System.Core.Entities.Notifications.NotificationRecipient>().GetAllAsync();
            var recipient = allRecipients.FirstOrDefault(r => r.NotificationId == request.NotificationId && r.UserId == currentUserId);

            if (recipient == null) return false;

            recipient.IsRead = true;
            recipient.ReadDate = System.DateTime.UtcNow;
            
            _unitOfWork.Repository<Smart_School_Managment_System.Core.Entities.Notifications.NotificationRecipient>().Update(recipient);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// جلب إشعارات المستخدم الحالي
        /// </summary>
        public async Task<List<NotificationDto>> Handle(GetUserNotificationsQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = long.Parse(_currentUserService.UserId ?? "0");
            
            // Get Recipients for this user
            var allRecipients = await _unitOfWork.Repository<Smart_School_Managment_System.Core.Entities.Notifications.NotificationRecipient>().GetAllAsync();
            
            // We need to allow Eager Loading for Notification details.
            // As a quick fix without changing Repository interface:
            // 1. Get User's recipients.
            // 2. Map manually or ensure AutoMapper can map from Recipient -> NotificationDto
            
            var userRecipients = allRecipients
                .Where(r => r.UserId == currentUserId);

            if (request.UnreadOnly)
            {
                userRecipients = userRecipients.Where(r => !r.IsRead);
            }
            
            var orderedRecipients = userRecipients.OrderByDescending(r => r.Id).ToList();

            // We need the details (Title, Message) which are in r.Notification
            // If Lazy Loading is enabled, this works. If not, they might be null.
            // Assuming Lazy Loading is ON or we perform a secondary lookup.
            // Given the complexity, let's assume we need to populate the DTO from Recipient + Notification.

            var mtos = new List<NotificationDto>();
            var notificationsRepo = _unitOfWork.Repository<Smart_School_Managment_System.Core.Entities.Notifications.Notification>();

            foreach(var r in orderedRecipients)
            {
                // Load notification if null (Manual Eager Load simulation)
                if (r.Notification == null)
                    r.Notification = await notificationsRepo.GetByIdAsync(r.NotificationId);

                if (r.Notification != null)
                {
                    mtos.Add(new NotificationDto
                    {
                        Id = r.NotificationId, // Use NotificationId for the DTO
                        Title = r.Notification.Title,
                        Message = r.Notification.Message,
                        IsRead = r.IsRead,
                        CreatedAt = r.Notification.SentDate,
                        UserId = r.UserId,
                        Type = r.Notification.NotificationType
                    });
                }
            }

            return mtos;
        }

        /// <summary>
        /// جلب عدد الإشعارات غير المقروءة
        /// </summary>
        public async Task<int> Handle(GetUnreadNotificationsCountQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = long.Parse(_currentUserService.UserId ?? "0");
            var allRecipients = await _unitOfWork.Repository<Smart_School_Managment_System.Core.Entities.Notifications.NotificationRecipient>().GetAllAsync();
            
            return allRecipients.Count(r => r.UserId == currentUserId && !r.IsRead);
        }

        // ==================== MESSAGE HANDLERS ====================

        /// <summary>
        /// معالجة إرسال رسالة جديدة
        /// </summary>
        public async Task<MessageDto> Handle(SendMessageCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = long.Parse(_currentUserService.UserId ?? "0");
            
            var message = _mapper.Map<Message>(request);
            message.SenderId = currentUserId;
            message.ReadAt = null;
            
            await _unitOfWork.Repository<Message>().AddAsync(message);
            await _unitOfWork.SaveChangesAsync();
            
            return _mapper.Map<MessageDto>(message);
        }

        /// <summary>
        /// معالجة قراءة الرسالة
        /// </summary>
        public async Task<bool> Handle(MarkMessageAsReadCommand request, CancellationToken cancellationToken)
        {
            var message = await _unitOfWork.Repository<Message>().GetByIdAsync(request.MessageId);
            if (message == null) return false;

            var currentUserId = long.Parse(_currentUserService.UserId ?? "0");
            if (message.ReceiverId != currentUserId)
                 throw new System.Exception("غير مصرح لك بقراءة هذه الرسالة"); // Only receiver marks as read

            if (!message.ReadAt.HasValue)
            {
                message.ReadAt = System.DateTime.UtcNow;
                _unitOfWork.Repository<Message>().Update(message);
                await _unitOfWork.SaveChangesAsync();
            }
            
            return true;
        }

        /// <summary>
        /// جلب صندوق الوارد
        /// </summary>
        public async Task<List<MessageDto>> Handle(GetUserInboxQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = long.Parse(_currentUserService.UserId ?? "0");
            var allMessages = await _unitOfWork.Repository<Message>().GetAllAsync();
            
            var inbox = allMessages
                .Where(m => m.ReceiverId == currentUserId && !m.ReceiverDeleted)
                .OrderByDescending(m => m.Id)
                .ToList();
                
            // Need to map sender names if possible. 
            // In a real optimized scenario, we'd use Include(m => m.Sender). 
            // Here we rely on Mapper or a loop if needed. 
            // Assuming default automapper behavior or simple mapping
            
            return _mapper.Map<List<MessageDto>>(inbox);
        }

        /// <summary>
        /// جلب الرسائل المرسلة
        /// </summary>
        public async Task<List<MessageDto>> Handle(GetUserSentMessagesQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = long.Parse(_currentUserService.UserId ?? "0");
            var allMessages = await _unitOfWork.Repository<Message>().GetAllAsync();
            
            var sent = allMessages
                .Where(m => m.SenderId == currentUserId && !m.SenderDeleted)
                .OrderByDescending(m => m.Id)
                .ToList();

            return _mapper.Map<List<MessageDto>>(sent);
        }

        /// <summary>
        /// جلب تفاصيل رسالة
        /// </summary>
        public async Task<MessageDto> Handle(GetMessageDetailsQuery request, CancellationToken cancellationToken)
        {
            var message = await _unitOfWork.Repository<Message>().GetByIdAsync(request.MessageId);
            if (message == null) return null;

            var currentUserId = long.Parse(_currentUserService.UserId ?? "0");
            
            // Authorization check
            if (message.SenderId != currentUserId && message.ReceiverId != currentUserId)
                throw new System.Exception("لا تملك صلاحية الوصول لهذه الرسالة");

            return _mapper.Map<MessageDto>(message);
        }
    }
}
