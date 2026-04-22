using MediatR;
using Smart_School_Managment_System.Application.DTOs.Academic;

namespace Smart_School_Managment_System.Application.Commands.Academic
{
    public class UpdateClassCommand : IRequest<ClassDto>
    {
        public long Id { get; set; }
        public string ClassName { get; set; }
        public long GradeId { get; set; }
        public int Capacity { get; set; }
    }

    public class DeleteClassCommand : IRequest<bool>
    {
        public long Id { get; set; }
    }
}
