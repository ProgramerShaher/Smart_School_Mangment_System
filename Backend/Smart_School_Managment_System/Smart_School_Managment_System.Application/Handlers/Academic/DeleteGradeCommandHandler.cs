using MediatR;
using Smart_School_Managment_System.Application.Commands.Academic;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Academic
{
    public class DeleteGradeCommandHandler : IRequestHandler<DeleteGradeCommand, bool>
    {
        private readonly IRepository<Grade> _gradeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteGradeCommandHandler(
            IRepository<Grade> gradeRepository,
            IUnitOfWork unitOfWork)
        {
            _gradeRepository = gradeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteGradeCommand request, CancellationToken cancellationToken)
        {
            var grade = await _gradeRepository.GetByIdAsync(request.Id);

            if (grade == null)
            {
                return false;
            }

            // Soft delete
            grade.IsDeleted = true;
            _gradeRepository.Update(grade);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
