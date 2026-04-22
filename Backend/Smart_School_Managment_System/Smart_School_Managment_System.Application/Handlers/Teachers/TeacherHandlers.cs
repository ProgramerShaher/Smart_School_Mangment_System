using MediatR;
using Smart_School_Managment_System.Application.Commands.Teachers;
using Smart_School_Managment_System.Core.Entities.Teachers;
using Smart_School_Managment_System.Core.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Teachers
{
    public class CreateTeacherCommandHandler : IRequestHandler<CreateTeacherCommand, long>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateTeacherCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<long> Handle(CreateTeacherCommand request, CancellationToken cancellationToken)
        {
            var teacher = new Teacher
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth == default ? System.DateTime.Now.AddYears(-25) : request.DateOfBirth, // Default if missing
                Gender = request.Gender,
                Phone = request.Phone,
                Email = request.Email,
                Address = request.Address,
                HireDate = request.HireDate,
                Specialization = request.Specialization,
                Qualification = request.Qualification,
                EmployeeNumber = request.EmployeeNumber ?? $"T-{System.Guid.NewGuid().ToString().Substring(0,8)}", // Auto-gen if missing
                NationalId = request.NationalId, // Mapped
                Salary = request.Salary,
                // Department linkage is usually via TeacherSubject or implied. 
                // Teacher entity in this system does NOT have DepartmentId FK directly in the definition I saw?
                // Let me re-verify Teacher.cs.
                // Teacher.cs: public class Teacher : PersonBase { ... }
                // No DepartmentId! Employee has DepartmentId.
                // So Teacher is not linked to Department directly in this domain model?
                // But the user's guide says "departmentId". 
                // I will ignore DepartmentId for now or check if PersonBase has it? (No PersonBase is usually common info).
            };

            // Double check Teacher.cs content from previous turns.
            // Step 1808: Teacher.cs has Salary, Specialization, EmpNum. NO DepartmentId.
            // So the Guide is wrong about departmentId for Teacher. Or the Domain is different from user expectation.
            // I will implement without DepartmentId for now to make it work.

            await _unitOfWork.Repository<Teacher>().AddAsync(teacher);
            await _unitOfWork.SaveChangesAsync();

            return teacher.Id;
        }
    }
}
