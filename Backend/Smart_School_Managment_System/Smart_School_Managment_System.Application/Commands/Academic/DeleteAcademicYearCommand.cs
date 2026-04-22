using MediatR;

namespace Smart_School_Managment_System.Application.Commands.Academic
{
    /// <summary>
    /// أمر حذف سنة دراسية
    /// </summary>
    public class DeleteAcademicYearCommand : IRequest<bool>
    {
        public long Id { get; set; }
    }
}
