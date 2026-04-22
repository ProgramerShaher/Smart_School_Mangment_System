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
    /// معالج أمر إنشاء مرحلة دراسية جديدة - Create Grade Command Handler
    /// </summary>
    public class CreateGradeCommandHandler : IRequestHandler<CreateGradeCommand, GradeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateGradeCommandHandler> _logger;

        public CreateGradeCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateGradeCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<GradeDto> Handle(CreateGradeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية إنشاء مرحلة دراسية جديدة: {GradeName}", request.GradeName);

                var repository = _unitOfWork.Repository<Grade>();

                // التحقق من عدم وجود مرحلة بنفس المستوى
                var existingGrade = await repository.SingleOrDefaultAsync(g => g.GradeLevel == request.GradeLevel);

                if (existingGrade != null)
                {
                    throw new InvalidOperationException($"المرحلة الدراسية بالمستوى '{request.GradeLevel}' موجودة بالفعل");
                }

                var grade = _mapper.Map<Grade>(request);
                await repository.AddAsync(grade);
                await _unitOfWork.SaveChangesAsync();

                var gradeDto = _mapper.Map<GradeDto>(grade);

                _logger.LogInformation("تم إنشاء المرحلة الدراسية بنجاح. المعرف: {Id}, الاسم: {GradeName}",
                    grade.Id, grade.GradeName);

                return gradeDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إنشاء المرحلة الدراسية: {GradeName}", request.GradeName);
                throw;
            }
        }
    }

    /// <summary>
    /// معالج أمر إنشاء صف دراسي جديد - Create Class Command Handler
    /// </summary>
    public class CreateClassCommandHandler : IRequestHandler<CreateClassCommand, ClassDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateClassCommandHandler> _logger;

        public CreateClassCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateClassCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ClassDto> Handle(CreateClassCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية إنشاء صف دراسي جديد: {ClassName}", request.ClassName);

                var gradeRepository = _unitOfWork.Repository<Grade>();
                var classRepository = _unitOfWork.Repository<Class>();

                // التحقق من وجود المرحلة الدراسية
                var grade = await gradeRepository.GetByIdAsync(request.GradeId);
                if (grade == null)
                {
                    throw new InvalidOperationException($"لم يتم العثور على المرحلة الدراسية بالمعرف {request.GradeId}");
                }

                // التحقق من عدم وجود صف بنفس الاسم في نفس المرحلة
                var existingClasses = await classRepository.FindAsync(c => c.ClassName == request.ClassName && c.GradeId == request.GradeId);
                
                if (existingClasses.Any())
                {
                    throw new InvalidOperationException($"الصف '{request.ClassName}' موجود بالفعل في هذه المرحلة");
                }

                var classEntity = _mapper.Map<Class>(request);
                await classRepository.AddAsync(classEntity);
                await _unitOfWork.SaveChangesAsync();

                // جلب الصف مع بيانات المرحلة
                var createdClass = await classRepository.GetByIdAsync(classEntity.Id);
                var gradeForClass = await gradeRepository.GetByIdAsync(createdClass.GradeId);
                
                var classDto = _mapper.Map<ClassDto>(createdClass);
                classDto.GradeName = gradeForClass?.GradeName;

                _logger.LogInformation("تم إنشاء الصف الدراسي بنجاح. المعرف: {Id}, الاسم: {ClassName}",
                    classEntity.Id, classEntity.ClassName);

                return classDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إنشاء الصف الدراسي: {ClassName}", request.ClassName);
                throw;
            }
        }
    }

    #endregion

    #region Query Handlers

    /// <summary>
    /// معالج استعلام جلب جميع المراحل الدراسية - Get All Grades Query Handler
    /// </summary>
    public class GetAllGradesQueryHandler : IRequestHandler<GetAllGradesQuery, List<GradeDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllGradesQueryHandler> _logger;

        public GetAllGradesQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetAllGradesQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<GradeDto>> Handle(GetAllGradesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية جلب المراحل الدراسية");

                var repository = _unitOfWork.Repository<Grade>();
                var allGrades = await repository.GetAllAsync();
                var query = allGrades.AsQueryable();

                // تطبيق الفلاتر
                if (request.IsActive.HasValue)
                {
                    query = query.Where(g => g.IsActive == request.IsActive.Value);
                }

                // الترتيب حسب رقم المرحلة
                if (request.OrderByLevel)
                {
                    query = query.OrderBy(g => g.GradeLevel);
                }

                var grades = query.ToList();
                var gradeDtos = _mapper.Map<List<GradeDto>>(grades);

                _logger.LogInformation("تم جلب {Count} مرحلة دراسية", gradeDtos.Count);

                return gradeDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب المراحل الدراسية");
                throw;
            }
        }
    }

    /// <summary>
    /// معالج استعلام جلب جميع الصفوف الدراسية - Get All Classes Query Handler
    /// </summary>
    public class GetAllClassesQueryHandler : IRequestHandler<GetAllClassesQuery, List<ClassDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllClassesQueryHandler> _logger;

        public GetAllClassesQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetAllClassesQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<ClassDto>> Handle(GetAllClassesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية جلب الصفوف الدراسية");

                var classRepository = _unitOfWork.Repository<Class>();
                var gradeRepository = _unitOfWork.Repository<Grade>();
                
                var allClasses = await classRepository.GetAllAsync();
                var query = allClasses.AsQueryable();

                // تطبيق الفلاتر
                if (request.IsActive.HasValue)
                {
                    query = query.Where(c => c.IsActive == request.IsActive.Value);
                }

                // الترتيب حسب اسم الصف
                query = query.OrderBy(c => c.ClassName);

                // Pagination
                var classes = query
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var classDtos = _mapper.Map<List<ClassDto>>(classes);
                
                // جلب أسماء المراحل
                foreach (var classDto in classDtos)
                {
                    var classEntity = classes.FirstOrDefault(c => c.Id == classDto.Id);
                    if (classEntity != null)
                    {
                        var grade = await gradeRepository.GetByIdAsync(classEntity.GradeId);
                        classDto.GradeName = grade?.GradeName;
                    }
                }

                _logger.LogInformation("تم جلب {Count} صف دراسي", classDtos.Count);

                return classDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب الصفوف الدراسية");
                throw;
            }
        }
    }

    /// <summary>
    /// معالج استعلام جلب الصفوف التابعة لمرحلة معينة - Get Classes By Grade Query Handler
    /// </summary>
    public class GetClassesByGradeQueryHandler : IRequestHandler<GetClassesByGradeQuery, List<ClassDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetClassesByGradeQueryHandler> _logger;

        public GetClassesByGradeQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetClassesByGradeQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<ClassDto>> Handle(GetClassesByGradeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية جلب الصفوف للمرحلة: {GradeId}", request.GradeId);

                var classRepository = _unitOfWork.Repository<Class>();
                var gradeRepository = _unitOfWork.Repository<Grade>();
                
                var classesByGrade = await classRepository.FindAsync(c => c.GradeId == request.GradeId);
                var query = classesByGrade.AsQueryable();

                // تطبيق الفلاتر
                if (request.IsActive.HasValue)
                {
                    query = query.Where(c => c.IsActive == request.IsActive.Value);
                }

                // الترتيب حسب اسم الصف
                var classes = query.OrderBy(c => c.ClassName).ToList();
                var classDtos = _mapper.Map<List<ClassDto>>(classes);
                
                // جلب اسم المرحلة
                var grade = await gradeRepository.GetByIdAsync(request.GradeId);
                foreach (var classDto in classDtos)
                {
                    classDto.GradeName = grade?.GradeName;
                }

                _logger.LogInformation("تم جلب {Count} صف دراسي للمرحلة {GradeId}", classDtos.Count, request.GradeId);

                return classDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب الصفوف للمرحلة: {GradeId}", request.GradeId);
                throw;
            }
        }
    }

    #endregion
}
