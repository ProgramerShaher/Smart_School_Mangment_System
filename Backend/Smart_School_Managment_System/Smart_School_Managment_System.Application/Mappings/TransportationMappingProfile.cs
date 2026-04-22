using AutoMapper;
using Smart_School_Managment_System.Application.Commands.Transportation;
using Smart_School_Managment_System.Application.DTOs.Transportation;
using Smart_School_Managment_System.Core.Entities.Transportation;

namespace Smart_School_Managment_System.Application.Mappings
{
    public class TransportationMappingProfile : Profile
    {
        public TransportationMappingProfile()
        {
            // Bus
            CreateMap<Bus, BusDto>();
            CreateMap<CreateBusCommand, Bus>();

            // Route
            CreateMap<Route, RouteDto>();
            CreateMap<CreateRouteCommand, Route>();

            // Subscription
            CreateMap<TransportSubscription, TransportSubscriptionDto>()
                .ForMember(dest => dest.BusNumber, opt => opt.MapFrom(src => src.Bus != null ? src.Bus.BusNumber : ""))
                .ForMember(dest => dest.RouteName, opt => opt.MapFrom(src => src.Route != null ? src.Route.RouteName : ""))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? src.Student.FullName : ""));
            
            CreateMap<AssignStudentToTransportCommand, TransportSubscription>();
        }
    }
}
