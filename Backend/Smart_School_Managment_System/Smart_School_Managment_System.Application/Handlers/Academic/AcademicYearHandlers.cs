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
    /// معالج أمر إنشاء سنة دراسية جديدة - Create Academic Year Command Handler
    /// </summary>
    public class CreateAcademicYearCommandHandler : IRequestHandler<CreateAcademicYearCommand, AcademicYearDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateAcademicYearCommandHandler> _logger;

        public CreateAcademicYearCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateAcademicYearCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<AcademicYearDto> Handle(CreateAcademicYearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية إنشاء سنة دراسية جديدة: {YearName}", request.YearName);

                var repository = _unitOfWork.Repository<AcademicYear>();

                // التحقق من عدم وجود سنة دراسية بنفس الاسم
                var existingYear = await repository.SingleOrDefaultAsync(y => y.YearName == request.YearName);

                if (existingYear != null)
                {
                    throw new InvalidOperationException($"السنة الدراسية '{request.YearName}' موجودة بالفعل");
                }

                // إذا كانت السنة الحالية، تعطيل جميع السنوات الأخرى
                if (request.IsCurrent)
                {
                    var currentYears = await repository.FindAsync(y => y.IsCurrent);
                    foreach (var year in currentYears)
                    {
                        year.IsCurrent = false;
                        repository.Update(year);
                    }
                }

                var academicYear = _mapper.Map<AcademicYear>(request);
                await repository.AddAsync(academicYear);
                await _unitOfWork.SaveChangesAsync();

                var academicYearDto = _mapper.Map<AcademicYearDto>(academicYear);

                _logger.LogInformation("تم إنشاء السنة الدراسية بنجاح. المعرف: {Id}, الاسم: {YearName}",
                    academicYear.Id, academicYear.YearName);

                return academicYearDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إنشاء السنة الدراسية: {YearName}", request.YearName);
                throw;
            }
        }
    }

    /// <summary>
    /// معالج أمر تحديث حالة السنة الدراسية - Update Academic Year Command Handler
    /// </summary>
    public class UpdateAcademicYearCommandHandler : IRequestHandler<UpdateAcademicYearCommand, AcademicYearDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateAcademicYearCommandHandler> _logger;

        public UpdateAcademicYearCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UpdateAcademicYearCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<AcademicYearDto> Handle(UpdateAcademicYearCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية تحديث السنة الدراسية: {Id}", request.Id);

                var repository = _unitOfWork.Repository<AcademicYear>();
                var academicYear = await repository.GetByIdAsync(request.Id);

                if (academicYear == null)
                {
                    throw new InvalidOperationException($"لم يتم العثور على السنة الدراسية بالمعرف {request.Id}");
                }

                // تحديث IsCurrent
                if (request.IsCurrent.HasValue && request.IsCurrent.Value)
                {
                    var currentYears = await repository.FindAsync(y => y.IsCurrent && y.Id != request.Id);
                    foreach (var year in currentYears)
                    {
                        year.IsCurrent = false;
                        repository.Update(year);
                    }
                    academicYear.IsCurrent = true;
                }
                else if (request.IsCurrent.HasValue)
                {
                    academicYear.IsCurrent = false;
                }

                // تحديث IsActive
                if (request.IsActive.HasValue)
                {
                    academicYear.IsActive = request.IsActive.Value;
                }

                repository.Update(academicYear);
                await _unitOfWork.SaveChangesAsync();

                var academicYearDto = _mapper.Map<AcademicYearDto>(academicYear);

                _logger.LogInformation("تم تحديث السنة الدراسية بنجاح. المعرف: {Id}", academicYear.Id);

                return academicYearDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تحديث السنة الدراسية: {Id}", request.Id);
                throw;
            }
        }
    }

    #endregion

    #region Query Handlers

    /// <summary>
    /// معالج استعلام جلب جميع السنوات الدراسية - Get All Academic Years Query Handler
    /// </summary>
    public class GetAllAcademicYearsQueryHandler : IRequestHandler<GetAllAcademicYearsQuery, List<AcademicYearDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllAcademicYearsQueryHandler> _logger;

        public GetAllAcademicYearsQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetAllAcademicYearsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<AcademicYearDto>> Handle(GetAllAcademicYearsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية جلب السنوات الدراسية");

                var repository = _unitOfWork.Repository<AcademicYear>();
                var allYears = await repository.GetAllAsync();
                var query = allYears.AsQueryable();

                // تطبيق الفلاتر
                if (request.IsActive.HasValue)
                {
                    query = query.Where(y => y.IsActive == request.IsActive.Value);
                }

                if (request.IsCurrent.HasValue)
                {
                    query = query.Where(y => y.IsCurrent == request.IsCurrent.Value);
                }

                // الترتيب حسب تاريخ البداية (الأحدث أولاً)
                query = query.OrderByDescending(y => y.StartDate);

                // Pagination
                var academicYears = query
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var academicYearDtos = _mapper.Map<List<AcademicYearDto>>(academicYears);

                _logger.LogInformation("تم جلب {Count} سنة دراسية", academicYearDtos.Count);

                return academicYearDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب السنوات الدراسية");
                throw;
            }
        }
    }

    /// <summary>
    /// معالج استعلام جلب جميع الفصول الدراسية - Get All Semesters Query Handler
    /// </summary>
    public class GetAllSemestersQueryHandler : IRequestHandler<GetAllSemestersQuery, List<SemesterDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllSemestersQueryHandler> _logger;

        public GetAllSemestersQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetAllSemestersQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<SemesterDto>> Handle(GetAllSemestersQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية جلب الفصول الدراسية");

                // ملاحظة: Semester يتم تخزينه كـ property في Timetable
                // يمكن إرجاع قائمة فارغة أو تنفيذ منطق مخصص
                var semesters = new List<SemesterDto>();

                _logger.LogInformation("تم جلب {Count} فصل دراسي", semesters.Count);

                return semesters;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب الفصول الدراسية");
                throw;
            }
        }
    }

    #endregion
}
