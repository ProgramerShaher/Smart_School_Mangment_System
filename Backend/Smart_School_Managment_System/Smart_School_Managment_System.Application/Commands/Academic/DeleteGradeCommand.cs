using MediatR;
using Smart_School_Managment_System.Application.DTOs.Academic;

namespace Smart_School_Managment_System.Application.Commands.Academic
{
    public class DeleteGradeCommand : IRequest<bool>
    {
        public long Id { get; set; }
    }
}
