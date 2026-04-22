using AutoMapper;
using Smart_School_Managment_System.Application.Commands.Parents;
using Smart_School_Managment_System.Application.DTOs.Fees;
using Smart_School_Managment_System.Application.DTOs.Parents;
using Smart_School_Managment_System.Core.Entities.Fees;
using Smart_School_Managment_System.Core.Entities.Students;

namespace Smart_School_Managment_System.Application.Mappings
{
    /// <summary>
    /// ملف تعريف AutoMapper لأولياء الأمور والرسوم
    /// </summary>
    public class ParentFeeMappingProfile : Profile
    {
        public ParentFeeMappingProfile()
        {
            // Parent Mappings
            CreateMap<Parent, ParentDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.FullNameAr, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone));

            CreateMap<CreateParentCommand, Parent>();
            CreateMap<UpdateParentCommand, Parent>();

            // FeeType Mappings
            CreateMap<FeeType, FeeTypeDto>();
            CreateMap<CreateFeeTypeDto, FeeType>();

            // StudentFee Mappings
            CreateMap<StudentFee, StudentFeeDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? src.Student.FullName : ""))
                .ForMember(dest => dest.FeeTypeName, opt => opt.MapFrom(src => src.FeeType != null ? src.FeeType.FeeTypeName : ""))
                .ForMember(dest => dest.AcademicYearName, opt => opt.MapFrom(src => src.AcademicYear != null ? src.AcademicYear.YearName : ""));

            // Payment Mappings
            CreateMap<Payment, PaymentDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.StudentFee != null && src.StudentFee.Student != null ? src.StudentFee.Student.FullName : ""))
                .ForMember(dest => dest.FeeTypeName, opt => opt.MapFrom(src => src.StudentFee != null && src.StudentFee.FeeType != null ? src.StudentFee.FeeType.FeeTypeName : ""));

            CreateMap<Payment, ReceiptDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.StudentFee != null && src.StudentFee.Student != null ? src.StudentFee.Student.FullName : ""))
                .ForMember(dest => dest.FeeTypeName, opt => opt.MapFrom(src => src.StudentFee != null && src.StudentFee.FeeType != null ? src.StudentFee.FeeType.FeeTypeName : ""))
                .ForMember(dest => dest.ParentName, opt => opt.Ignore())
                .ForMember(dest => dest.IssuedBy, opt => opt.Ignore());
        }
    }
}
