using AutoMapper;
using Smart_School_Managment_System.Application.DTOs.Students;
using Smart_School_Managment_System.Core.Entities.Attendance;
using Smart_School_Managment_System.Core.Entities.Students;

namespace Smart_School_Managment_System.Application.Mappings
{
    /// <summary>
    /// ملف تعريف التحويلات لوحدة شؤون الطلاب
    /// AutoMapper Profile for Student Affairs Module
    /// </summary>
    public class StudentAffairsMappingProfile : Profile
    {
        public StudentAffairsMappingProfile()
        {
            // ═══════════════════════════════════════════════════════
            // Student Mappings
            // ═══════════════════════════════════════════════════════
            
            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.FullName, 
                    opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.SecondName, opt => opt.MapFrom(src => src.SecondName))
                .ForMember(dest => dest.ThirdName, opt => opt.MapFrom(src => src.ThirdName))
                .ForMember(dest => dest.FourthName, opt => opt.MapFrom(src => src.FourthName))
                .ForMember(dest => dest.Allergies, opt => opt.MapFrom(src => src.Allergies))
                .ForMember(dest => dest.ChronicDiseases, opt => opt.MapFrom(src => src.ChronicDiseases))
                .ForMember(dest => dest.Medications, opt => opt.MapFrom(src => src.Medications))
                .ForMember(dest => dest.Height, opt => opt.MapFrom(src => src.Height))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight))
                .ForMember(dest => dest.PreviousSchool, opt => opt.MapFrom(src => src.PreviousSchool))
                .ForMember(dest => dest.PreviousGrade, opt => opt.MapFrom(src => src.PreviousGrade))
                .ForMember(dest => dest.EmergencyContactName, opt => opt.MapFrom(src => src.EmergencyContactName))
                .ForMember(dest => dest.EmergencyContactPhone, opt => opt.MapFrom(src => src.EmergencyContactPhone))
                .ForMember(dest => dest.EmergencyContactRelation, opt => opt.MapFrom(src => src.EmergencyContactRelation));

            // Mapping for CreateStudentCommand -> Student
            CreateMap<Commands.Students.CreateStudentCommand, Student>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.Status, opt => opt.Ignore()) // Set in Handler
                .ForMember(dest => dest.AdmissionNumber, opt => opt.Ignore()) // Set in Handler
                .ForMember(dest => dest.Enrollments, opt => opt.Ignore())
                .ForMember(dest => dest.StudentParents, opt => opt.Ignore())
                .ForMember(dest => dest.Attendances, opt => opt.Ignore())
                .ForMember(dest => dest.StudentExams, opt => opt.Ignore())
                .ForMember(dest => dest.StudentFees, opt => opt.Ignore())
                .ForMember(dest => dest.Loans, opt => opt.Ignore())
                .ForMember(dest => dest.TransportSubscriptions, opt => opt.Ignore())
                .ForMember(dest => dest.SecondName, opt => opt.MapFrom(src => src.SecondName))
                .ForMember(dest => dest.ThirdName, opt => opt.MapFrom(src => src.ThirdName))
                .ForMember(dest => dest.FourthName, opt => opt.MapFrom(src => src.FourthName))
                .ForMember(dest => dest.Allergies, opt => opt.MapFrom(src => src.Allergies))
                .ForMember(dest => dest.ChronicDiseases, opt => opt.MapFrom(src => src.ChronicDiseases))
                .ForMember(dest => dest.Medications, opt => opt.MapFrom(src => src.Medications))
                .ForMember(dest => dest.Height, opt => opt.MapFrom(src => src.Height))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight))
                .ForMember(dest => dest.PreviousSchool, opt => opt.MapFrom(src => src.PreviousSchool))
                .ForMember(dest => dest.PreviousGrade, opt => opt.MapFrom(src => src.PreviousGrade))
                .ForMember(dest => dest.EmergencyContactName, opt => opt.MapFrom(src => src.EmergencyContactName))
                .ForMember(dest => dest.EmergencyContactPhone, opt => opt.MapFrom(src => src.EmergencyContactPhone))
                .ForMember(dest => dest.EmergencyContactRelation, opt => opt.MapFrom(src => src.EmergencyContactRelation));

            CreateMap<Student, StudentListDto>()
                .ForMember(dest => dest.FullName, 
                    opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.GradeLevel, opt => opt.Ignore()) // يتم ملؤه من Handler
                .ForMember(dest => dest.SectionName, opt => opt.Ignore()); // يتم ملؤه من Handler

            CreateMap<Student, StudentDetailDto>()
                .ForMember(dest => dest.Parents, opt => opt.Ignore()) // يتم ملؤه من Handler
                .ForMember(dest => dest.CurrentEnrollment, opt => opt.Ignore()); // يتم ملؤه من Handler

            // ═══════════════════════════════════════════════════════
            // Parent Mappings
            // ═══════════════════════════════════════════════════════
            
            CreateMap<Parent, ParentDto>()
                .ForMember(dest => dest.FullName, 
                    opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.IsPrimaryContact, opt => opt.Ignore()) // من StudentParent
                .ForMember(dest => dest.IsEmergencyContact, opt => opt.Ignore()); // من StudentParent

            CreateMap<CreateParentDto, Parent>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.StudentParents, opt => opt.Ignore())
                .ForMember(dest => dest.DateOfBirth, opt => opt.Ignore()) // PersonBase property
                .ForMember(dest => dest.SecondName, opt => opt.MapFrom(src => src.SecondName))
                .ForMember(dest => dest.ThirdName, opt => opt.MapFrom(src => src.ThirdName))
                .ForMember(dest => dest.FourthName, opt => opt.MapFrom(src => src.FourthName));

            // ═══════════════════════════════════════════════════════
            // Enrollment Mappings
            // ═══════════════════════════════════════════════════════
            
            CreateMap<Enrollment, EnrollmentDto>()
                .ForMember(dest => dest.StudentName, 
                    opt => opt.MapFrom(src => $"{src.Student.FirstName} {src.Student.LastName}"))
                .ForMember(dest => dest.SectionName, 
                    opt => opt.MapFrom(src => src.Section.SectionName))
                .ForMember(dest => dest.AcademicYearName, 
                    opt => opt.MapFrom(src => src.AcademicYear.YearName));

            // ═══════════════════════════════════════════════════════
            // Attendance Mappings
            // ═══════════════════════════════════════════════════════
            
            CreateMap<StudentAttendance, AttendanceDto>()
                .ForMember(dest => dest.StudentName, 
                    opt => opt.MapFrom(src => $"{src.Student.FirstName} {src.Student.LastName}"));
        }
    }
}
