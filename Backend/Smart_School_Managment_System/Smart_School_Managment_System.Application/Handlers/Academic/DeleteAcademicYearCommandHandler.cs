using MediatR;
using Smart_School_Managment_System.Application.Commands.Academic;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Academic
{
    /// <summary>
    /// معالج أمر حذف سنة دراسية
    /// </summary>
    public class DeleteAcademicYearCommandHandler : IRequestHandler<DeleteAcademicYearCommand, bool>
    {
        private readonly IRepository<AcademicYear> _academicYearRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteAcademicYearCommandHandler(
            IRepository<AcademicYear> academicYearRepository,
            IUnitOfWork unitOfWork)
        {
            _academicYearRepository = academicYearRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteAcademicYearCommand request, CancellationToken cancellationToken)
        {
            var academicYear = await _academicYearRepository.GetByIdAsync(request.Id);

            if (academicYear == null)
            {
                return false;
            }

            // Soft delete
            academicYear.IsDeleted = true;
            _academicYearRepository.Update(academicYear);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
