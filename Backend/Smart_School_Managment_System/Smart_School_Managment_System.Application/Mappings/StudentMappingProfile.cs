using AutoMapper;
using Smart_School_Managment_System.Application.Commands.Students;
using Smart_School_Managment_System.Application.DTOs.Students;
using Smart_School_Managment_System.Core.Entities.Students;

namespace Smart_School_Managment_System.Application.Mappings
{
    /// <summary>
    /// ملف تعريف AutoMapper للطلاب - Student Mapping Profile
    /// يحدد كيفية تحويل الكيانات إلى DTOs والعكس
    /// </summary>
    public class StudentMappingProfile : Profile
    {
        public StudentMappingProfile()
        {
            // ═══════════════════════════════════════════════════════
            // Entity → DTO (للقراءة)
            // ═══════════════════════════════════════════════════════

            /// <summary>
            /// تحويل Student Entity إلى StudentDto
            /// يستخدم عند جلب البيانات من قاعدة البيانات
            /// </summary>
            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

            // ═══════════════════════════════════════════════════════
            // Command → Entity (للكتابة)
            // ═══════════════════════════════════════════════════════

            /// <summary>
            /// تحويل CreateStudentCommand إلى Student Entity
            /// يستخدم عند إنشاء طالب جديد
            /// ملاحظة: CreatedAt و IsActive و IsDeleted يتم تعيينهم تلقائياً في DbContext
            /// </summary>
            CreateMap<CreateStudentCommand, Student>()
                .ForMember(dest => dest.PhotoPath, opt => opt.MapFrom(src => src.PhotoUrl)) // Map to new property
                .ForMember(dest => dest.PhotoUrl, opt => opt.MapFrom(src => src.PhotoUrl)); // Maintain legacy property

            /// <summary>
            /// تحويل UpdateStudentCommand إلى Student Entity
            /// يستخدم عند تحديث بيانات طالب موجود
            /// ملاحظة: UpdatedAt يتم تحديثه تلقائياً في DbContext
            /// </summary>
            CreateMap<UpdateStudentCommand, Student>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // لا نحدث الـ Id
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()) // نحافظ على تاريخ الإنشاء الأصلي
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.RowVersion, opt => opt.Ignore())
                .ForMember(dest => dest.PhotoPath, opt => opt.MapFrom(src => src.PhotoUrl)) // Map to new property
                .ForMember(dest => dest.PhotoUrl, opt => opt.MapFrom(src => src.PhotoUrl)); // Maintain legacy property
        }
    }
}
