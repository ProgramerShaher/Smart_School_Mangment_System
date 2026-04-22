using AutoMapper;
using Smart_School_Managment_System.Application.Commands.Communication;
using Smart_School_Managment_System.Application.DTOs.Communication;
using Smart_School_Managment_System.Core.Entities.Communication;
using Smart_School_Managment_System.Core.Entities.Notifications;

namespace Smart_School_Managment_System.Application.Mappings
{
    public class CommunicationMappingProfile : Profile
    {
        public CommunicationMappingProfile()
        {
            // Notification
            CreateMap<Notification, NotificationDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.NotificationType));

            // Message
            CreateMap<Message, MessageDto>()
                .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => src.Sender != null ? src.Sender.Username : "Unknown"))
                .ForMember(dest => dest.ReceiverName, opt => opt.MapFrom(src => src.Receiver != null ? src.Receiver.Username : "Unknown"))
                .ForMember(dest => dest.IsRead, opt => opt.MapFrom(src => src.ReadAt.HasValue));

            CreateMap<SendMessageCommand, Message>();
        }
    }
}
