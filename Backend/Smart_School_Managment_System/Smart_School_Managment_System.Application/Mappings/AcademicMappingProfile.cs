using AutoMapper;
using Smart_School_Managment_System.Application.Commands.Academic;
using Smart_School_Managment_System.Application.DTOs.Academic;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Timetable;
using System.Linq;

namespace Smart_School_Managment_System.Application.Mappings
{
    /// <summary>
    /// ملف تعريف AutoMapper للوحدة الأكاديمية - Academic Mapping Profile
    /// يحدد كيفية تحويل الكيانات الأكاديمية إلى DTOs والعكس
    /// </summary>
    public class AcademicMappingProfile : Profile
    {
        public AcademicMappingProfile()
        {
            // ═══════════════════════════════════════════════════════
            // Academic Year Mappings
            // ═══════════════════════════════════════════════════════

            CreateMap<AcademicYear, AcademicYearDto>();
            CreateMap<CreateAcademicYearCommand, AcademicYear>();
            CreateMap<UpdateAcademicYearCommand, AcademicYear>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.YearName, opt => opt.Ignore())
                .ForMember(dest => dest.StartDate, opt => opt.Ignore())
                .ForMember(dest => dest.EndDate, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.RowVersion, opt => opt.Ignore());

            // ═══════════════════════════════════════════════════════
            // Semester Mappings
            // ملاحظة: Semester قد يكون property في AcademicYear أو كيان منفصل
            // يجب تعديل هذا بناءً على البنية الفعلية
            // ═══════════════════════════════════════════════════════

            CreateMap<CreateSemesterCommand, SemesterDto>();

            // ═══════════════════════════════════════════════════════
            // Grade (Level) Mappings
            // ═══════════════════════════════════════════════════════

            CreateMap<Grade, GradeDto>()
                .ForMember(dest => dest.ClassesCount, 
                    opt => opt.MapFrom(src => src.Classes != null ? src.Classes.Count : 0));
            
            CreateMap<CreateGradeCommand, Grade>();

            // ═══════════════════════════════════════════════════════
            // Class Mappings
            // ═══════════════════════════════════════════════════════

            CreateMap<Class, ClassDto>()
                .ForMember(dest => dest.GradeName, 
                    opt => opt.MapFrom(src => src.Grade != null ? src.Grade.GradeName : string.Empty))
                .ForMember(dest => dest.CurrentStudentsCount, 
                    opt => opt.MapFrom(src => 0)); // TODO: حساب عدد الطلاب الفعلي من Enrollments
            
            CreateMap<CreateClassCommand, Class>();

            // ═══════════════════════════════════════════════════════
            // Subject Mappings
            // ═══════════════════════════════════════════════════════

            CreateMap<Subject, SubjectDto>();
            CreateMap<CreateSubjectCommand, Subject>();
            CreateMap<UpdateSubjectCommand, Subject>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SubjectCode, opt => opt.Ignore()) // لا نسمح بتغيير الكود
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.RowVersion, opt => opt.Ignore());

            // ═══════════════════════════════════════════════════════
            // Timetable Mappings
            // ═══════════════════════════════════════════════════════

            CreateMap<Timetable, TimetableDto>()
                .ForMember(dest => dest.SectionName, 
                    opt => opt.MapFrom(src => src.Section != null ? src.Section.SectionName : string.Empty))
                .ForMember(dest => dest.AcademicYearName, 
                    opt => opt.MapFrom(src => src.AcademicYear != null ? src.AcademicYear.YearName : string.Empty))
                .ForMember(dest => dest.Periods, 
                    opt => opt.MapFrom(src => src.TimetablePeriods));
            
            CreateMap<CreateTimetableCommand, Timetable>();

            // ═══════════════════════════════════════════════════════
            // Timetable Period Mappings
            // ═══════════════════════════════════════════════════════

            CreateMap<TimetablePeriod, TimetablePeriodDto>()
                .ForMember(dest => dest.SubjectName, 
                    opt => opt.MapFrom(src => src.Subject != null ? src.Subject.SubjectName : string.Empty))
                .ForMember(dest => dest.TeacherName, 
                    opt => opt.MapFrom(src => src.Teacher != null ? src.Teacher.FullName : string.Empty));
            
            CreateMap<CreateTimetablePeriodCommand, TimetablePeriod>();
        }
    }
}
