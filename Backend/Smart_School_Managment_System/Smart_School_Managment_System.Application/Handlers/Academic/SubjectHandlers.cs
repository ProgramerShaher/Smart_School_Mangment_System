using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.Commands.Academic;
using Smart_School_Managment_System.Application.DTOs.Academic;
using Smart_School_Managment_System.Application.Queries.Academic;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Academic
{
    #region Command Handlers

    /// <summary>
    /// معالج أمر إنشاء مادة دراسية جديدة - Create Subject Command Handler
    /// </summary>
    public class CreateSubjectCommandHandler : IRequestHandler<CreateSubjectCommand, SubjectDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateSubjectCommandHandler> _logger;

        public CreateSubjectCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateSubjectCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<SubjectDto> Handle(CreateSubjectCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية إنشاء مادة دراسية جديدة: {SubjectName}", request.SubjectName);

                var repository = _unitOfWork.Repository<Subject>();

                // التحقق من عدم وجود مادة بنفس الكود
                var existingSubject = await repository.SingleOrDefaultAsync(s => s.SubjectCode == request.SubjectCode);

                if (existingSubject != null)
                {
                    throw new InvalidOperationException($"كود المادة '{request.SubjectCode}' موجود بالفعل");
                }

                var subject = _mapper.Map<Subject>(request);
                await repository.AddAsync(subject);
                await _unitOfWork.SaveChangesAsync();

                var subjectDto = _mapper.Map<SubjectDto>(subject);

                _logger.LogInformation("تم إنشاء المادة الدراسية بنجاح. المعرف: {Id}, الاسم: {SubjectName}",
                    subject.Id, subject.SubjectName);

                return subjectDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إنشاء المادة الدراسية: {SubjectName}", request.SubjectName);
                throw;
            }
        }
    }

    /// <summary>
    /// معالج أمر تحديث بيانات مادة دراسية - Update Subject Command Handler
    /// </summary>
    public class UpdateSubjectCommandHandler : IRequestHandler<UpdateSubjectCommand, SubjectDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateSubjectCommandHandler> _logger;

        public UpdateSubjectCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UpdateSubjectCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<SubjectDto> Handle(UpdateSubjectCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية تحديث المادة الدراسية: {Id}", request.Id);

                var repository = _unitOfWork.Repository<Subject>();
                var subject = await repository.GetByIdAsync(request.Id);

                if (subject == null)
                {
                    throw new InvalidOperationException($"لم يتم العثور على المادة الدراسية بالمعرف {request.Id}");
                }

                // تحديث البيانات
                subject.SubjectName = request.SubjectName;
                subject.Credits = request.Credits;
                subject.Description = request.Description;
                subject.IsOptional = request.IsOptional;

                repository.Update(subject);
                await _unitOfWork.SaveChangesAsync();

                var subjectDto = _mapper.Map<SubjectDto>(subject);

                _logger.LogInformation("تم تحديث المادة الدراسية بنجاح. المعرف: {Id}", subject.Id);

                return subjectDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تحديث المادة الدراسية: {Id}", request.Id);
                throw;
            }
        }
    }

    /// <summary>
    /// معالج أمر حذف مادة دراسية (Soft Delete) - Delete Subject Command Handler
    /// </summary>
    public class DeleteSubjectCommandHandler : IRequestHandler<DeleteSubjectCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteSubjectCommandHandler> _logger;

        public DeleteSubjectCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeleteSubjectCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteSubjectCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية حذف المادة الدراسية: {Id}", request.Id);

                var repository = _unitOfWork.Repository<Subject>();
                var subject = await repository.GetByIdAsync(request.Id);

                if (subject == null)
                {
                    _logger.LogWarning("لم يتم العثور على المادة الدراسية بالمعرف {Id}", request.Id);
                    return false;
                }

                // Soft Delete
                repository.Delete(subject);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("تم حذف المادة الدراسية بنجاح. المعرف: {Id}", request.Id);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء حذف المادة الدراسية: {Id}", request.Id);
                throw;
            }
        }
    }

    #endregion

    #region Query Handlers

    /// <summary>
    /// معالج استعلام جلب جميع المواد الدراسية - Get All Subjects Query Handler
    /// </summary>
    public class GetAllSubjectsQueryHandler : IRequestHandler<GetAllSubjectsQuery, List<SubjectDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllSubjectsQueryHandler> _logger;

        public GetAllSubjectsQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetAllSubjectsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<SubjectDto>> Handle(GetAllSubjectsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية جلب المواد الدراسية");

                var repository = _unitOfWork.Repository<Subject>();
                var allSubjects = await repository.GetAllAsync();
                var query = allSubjects.AsQueryable();

                // تطبيق الفلاتر
                if (request.IsOptional.HasValue)
                {
                    query = query.Where(s => s.IsOptional == request.IsOptional.Value);
                }

                if (request.IsActive.HasValue)
                {
                    query = query.Where(s => s.IsActive == request.IsActive.Value);
                }

                // الترتيب حسب اسم المادة
                query = query.OrderBy(s => s.SubjectName);

                // Pagination
                var subjects = query
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var subjectDtos = _mapper.Map<List<SubjectDto>>(subjects);

                _logger.LogInformation("تم جلب {Count} مادة دراسية", subjectDtos.Count);

                return subjectDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب المواد الدراسية");
                throw;
            }
        }
    }

    /// <summary>
    /// معالج استعلام جلب مادة واحدة بالمعرف - Get Subject By Id Query Handler
    /// </summary>
    public class GetSubjectByIdQueryHandler : IRequestHandler<GetSubjectByIdQuery, SubjectDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetSubjectByIdQueryHandler> _logger;

        public GetSubjectByIdQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetSubjectByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<SubjectDto> Handle(GetSubjectByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية جلب المادة الدراسية: {Id}", request.Id);

                var repository = _unitOfWork.Repository<Subject>();
                var subject = await repository.GetByIdAsync(request.Id);

                if (subject == null)
                {
                    _logger.LogWarning("لم يتم العثور على المادة الدراسية بالمعرف {Id}", request.Id);
                    return null;
                }

                var subjectDto = _mapper.Map<SubjectDto>(subject);

                _logger.LogInformation("تم جلب المادة الدراسية بنجاح. المعرف: {Id}", subject.Id);

                return subjectDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب المادة الدراسية: {Id}", request.Id);
                throw;
            }
        }
    }

    #endregion
}
