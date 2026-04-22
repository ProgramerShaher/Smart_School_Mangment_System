using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.Commands.Exams;
using Smart_School_Managment_System.Application.DTOs.Exams;
using Smart_School_Managment_System.Core.Entities.Exams;
using Smart_School_Managment_System.Core.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Exams
{
    /// <summary>
    /// معالج إنشاء نوع امتحان
    /// </summary>
    public class CreateExamTypeHandler : IRequestHandler<CreateExamTypeCommand, ExamTypeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateExamTypeHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ExamTypeDto> Handle(CreateExamTypeCommand request, CancellationToken cancellationToken)
        {
            var examType = _mapper.Map<ExamType>(request);
            
            var repository = _unitOfWork.Repository<ExamType>();
            await repository.AddAsync(examType);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ExamTypeDto>(examType);
        }
    }

    /// <summary>
    /// معالج إعداد امتحان جديد
    /// </summary>
    public class CreateExamSetupHandler : IRequestHandler<CreateExamSetupCommand, ExamSetupDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateExamSetupHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ExamSetupDto> Handle(CreateExamSetupCommand request, CancellationToken cancellationToken)
        {
            // التحقق من عدم وجود امتحان مكرر
            var examRepository = _unitOfWork.Repository<Exam>();
            var exists = await examRepository.AnyAsync(e => 
                e.SubjectId == request.SubjectId &&
                e.GradeId == request.GradeId &&
                e.ExamTypeId == request.ExamTypeId &&
                e.AcademicYearId == request.AcademicYearId &&
                e.Term == request.Term);

            if (exists)
                throw new System.Exception("امتحان مماثل موجود بالفعل لهذه المادة والصف في نفس الفصل الدراسي");

            var exam = _mapper.Map<Exam>(request);
            
            await examRepository.AddAsync(exam);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ExamSetupDto>(exam);
        }
    }
}
