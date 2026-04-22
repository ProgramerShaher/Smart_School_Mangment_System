using AutoMapper;
using Smart_School_Managment_System.Application.Commands.Exams;
using Smart_School_Managment_System.Application.DTOs.Exams;
using Smart_School_Managment_System.Core.Entities.Exams;

namespace Smart_School_Managment_System.Application.Mappings
{
    public class ExamMappingProfile : Profile
    {
        public ExamMappingProfile()
        {
            // ExamType mappings
            CreateMap<CreateExamTypeCommand, ExamType>();
            CreateMap<ExamType, ExamTypeDto>();

            // Exam/ExamSetup mappings
            CreateMap<CreateExamSetupCommand, Exam>();
            CreateMap<Exam, ExamSetupDto>()
                .ForMember(dest => dest.ExamTypeName, opt => opt.MapFrom(src => src.ExamType.TypeNameAr))
                .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.Subject.SubjectName))
                .ForMember(dest => dest.GradeName, opt => opt.MapFrom(src => src.Grade.GradeName))
                .ForMember(dest => dest.AcademicYearName, opt => opt.MapFrom(src => src.AcademicYear.YearName));

            // ExamResult/StudentGrade mappings
            CreateMap<ExamResult, StudentGradeDto>()
                .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.StudentExam.StudentId))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => $"{src.StudentExam.Student.FirstName} {src.StudentExam.Student.LastName}"))
                .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.Subject.SubjectName))
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.Teacher != null ? $"{src.Teacher.FirstName} {src.Teacher.LastName}" : null));
        }
    }
}
