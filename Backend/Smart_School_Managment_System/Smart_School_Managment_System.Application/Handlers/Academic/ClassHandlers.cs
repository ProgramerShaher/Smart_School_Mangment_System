using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.Commands.Academic;
using Smart_School_Managment_System.Application.DTOs.Academic;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Academic
{
    public class UpdateClassCommandHandler : IRequestHandler<UpdateClassCommand, ClassDto>
    {
        private readonly IRepository<Class> _classRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateClassCommandHandler(
            IRepository<Class> classRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _classRepository = classRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ClassDto> Handle(UpdateClassCommand request, CancellationToken cancellationToken)
        {
            var classEntity = await _classRepository.GetByIdAsync(request.Id);

            if (classEntity == null)
            {
                throw new System.Exception($"Class with ID {request.Id} not found");
            }

            classEntity.ClassName = request.ClassName;
            classEntity.GradeId = request.GradeId;
            classEntity.Capacity = request.Capacity;

            _classRepository.Update(classEntity);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ClassDto>(classEntity);
        }
    }

    public class DeleteClassCommandHandler : IRequestHandler<DeleteClassCommand, bool>
    {
        private readonly IRepository<Class> _classRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteClassCommandHandler(
            IRepository<Class> classRepository,
            IUnitOfWork unitOfWork)
        {
            _classRepository = classRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteClassCommand request, CancellationToken cancellationToken)
        {
            var classEntity = await _classRepository.GetByIdAsync(request.Id);

            if (classEntity == null)
            {
                return false;
            }

            classEntity.IsDeleted = true;
            _classRepository.Update(classEntity);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
