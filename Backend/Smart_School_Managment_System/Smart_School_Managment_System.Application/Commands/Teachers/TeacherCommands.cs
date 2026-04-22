using MediatR;
using Smart_School_Managment_System.Application.DTOs.HR; // Assuming we can mistakenly use EmployeeDto or create TeacherDto. Let's allow simple return for now or use generic ID.
// Actually better to have TeacherDto. But for speed, I will use EmployeeDto or specific TeacherDto if I can find/make one.
// Let's check if TeacherDto exists. If not, I'll make a simple one inside the same file or use generic object.
// Checking previous DTOs... I will define a TeacherDto here for simplicity or usage.

namespace Smart_School_Managment_System.Application.Commands.Teachers
{
    public class CreateTeacherCommand : IRequest<long> // Return ID
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public System.DateTime DateOfBirth { get; set; } // Optional in guide but good to have
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public System.DateTime HireDate { get; set; }
        public string Specialization { get; set; }
        public string Qualification { get; set; }
        public long DepartmentId { get; set; }
        public string EmployeeNumber { get; set; }
        public string NationalId { get; set; } // Required by DB
        public decimal Salary { get; set; } // Added as per entity
    }

    public class UpdateTeacherCommand : IRequest<bool>
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Specialization { get; set; }
        public decimal Salary { get; set; }
    }

    public class DeleteTeacherCommand : IRequest<bool>
    {
        public long Id { get; set; }
    }
}
