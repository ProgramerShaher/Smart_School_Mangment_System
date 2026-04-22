using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.Commands.Academic;
using Smart_School_Managment_System.Application.DTOs.Academic;
using Smart_School_Managment_System.Application.Queries.Academic;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Timetable;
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
    /// معالج أمر إنشاء جدول دراسي جديد - Create Timetable Command Handler
    /// </summary>
    public class CreateTimetableCommandHandler : IRequestHandler<CreateTimetableCommand, TimetableDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateTimetableCommandHandler> _logger;

        public CreateTimetableCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateTimetableCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<TimetableDto> Handle(CreateTimetableCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية إنشاء جدول دراسي جديد للشعبة: {SectionId}", request.SectionId);

                var repository = _unitOfWork.Repository<Timetable>();

                // التحقق من عدم وجود جدول نشط لنفس الشعبة في نفس الفترة
                var existingTimetables = await repository.FindAsync(t => 
                    t.SectionId == request.SectionId 
                    && t.AcademicYearId == request.AcademicYearId
                    && t.Semester == request.Semester
                    && (!t.EffectiveTo.HasValue || t.EffectiveTo >= DateTime.UtcNow));

                if (existingTimetables.Any())
                {
                    throw new InvalidOperationException("يوجد جدول نشط بالفعل لهذه الشعبة في هذا الفصل الدراسي");
                }

                var timetable = _mapper.Map<Timetable>(request);
                await repository.AddAsync(timetable);
                await _unitOfWork.SaveChangesAsync();

                var timetableDto = _mapper.Map<TimetableDto>(timetable);

                _logger.LogInformation("تم إنشاء الجدول الدراسي بنجاح. المعرف: {Id}", timetable.Id);

                return timetableDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إنشاء الجدول الدراسي للشعبة: {SectionId}", request.SectionId);
                throw;
            }
        }
    }

    /// <summary>
    /// معالج أمر إنشاء فترة جدول (حصة) جديدة - Create Timetable Period Command Handler
    /// </summary>
    public class CreateTimetablePeriodCommandHandler : IRequestHandler<CreateTimetablePeriodCommand, TimetablePeriodDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateTimetablePeriodCommandHandler> _logger;

        public CreateTimetablePeriodCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateTimetablePeriodCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<TimetablePeriodDto> Handle(CreateTimetablePeriodCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية إنشاء حصة دراسية جديدة للجدول: {TimetableId}", request.TimetableId);

                var periodRepository = _unitOfWork.Repository<TimetablePeriod>();

                // التحقق من عدم تداخل حصص المعلم
                var teacherConflicts = await periodRepository.FindAsync(p => 
                    p.TeacherId == request.TeacherId
                    && p.DayOfWeek == request.DayOfWeek
                    && ((p.StartTime <= request.StartTime && p.EndTime > request.StartTime)
                        || (p.StartTime < request.EndTime && p.EndTime >= request.EndTime)
                        || (p.StartTime >= request.StartTime && p.EndTime <= request.EndTime)));

                if (teacherConflicts.Any())
                {
                    throw new InvalidOperationException($"المعلم لديه حصة أخرى في نفس الوقت يوم {request.DayOfWeek}");
                }

                var period = _mapper.Map<TimetablePeriod>(request);
                await periodRepository.AddAsync(period);
                await _unitOfWork.SaveChangesAsync();

                var periodDto = _mapper.Map<TimetablePeriodDto>(period);

                _logger.LogInformation("تم إنشاء الحصة الدراسية بنجاح. المعرف: {Id}", period.Id);

                return periodDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إنشاء الحصة الدراسية للجدول: {TimetableId}", request.TimetableId);
                throw;
            }
        }
    }

    #endregion

    #region Query Handlers

    /// <summary>
    /// معالج استعلام جلب الجدول الدراسي لصف معين - Get Timetable By Class Query Handler
    /// </summary>
    public class GetTimetableByClassQueryHandler : IRequestHandler<GetTimetableByClassQuery, TimetableDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetTimetableByClassQueryHandler> _logger;

        public GetTimetableByClassQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetTimetableByClassQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<TimetableDto> Handle(GetTimetableByClassQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية جلب الجدول الدراسي للصف: {ClassId}", request.ClassId);

                var repository = _unitOfWork.Repository<Timetable>();
                var allTimetables = await repository.FindAsync(t => t.SectionId == request.ClassId);
                var query = allTimetables.AsQueryable();

                // فلترة حسب السنة الدراسية
                if (request.AcademicYearId.HasValue)
                {
                    query = query.Where(t => t.AcademicYearId == request.AcademicYearId.Value);
                }

                // فلترة حسب الفصل الدراسي
                if (!string.IsNullOrEmpty(request.Semester))
                {
                    query = query.Where(t => t.Semester == request.Semester);
                }

                var timetable = query.FirstOrDefault();

                if (timetable == null)
                {
                    _logger.LogWarning("لم يتم العثور على جدول دراسي للصف: {ClassId}", request.ClassId);
                    return null;
                }

                var timetableDto = _mapper.Map<TimetableDto>(timetable);

                _logger.LogInformation("تم جلب الجدول الدراسي بنجاح للصف: {ClassId}", request.ClassId);

                return timetableDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب الجدول الدراسي للصف: {ClassId}", request.ClassId);
                throw;
            }
        }
    }

    /// <summary>
    /// معالج استعلام جلب الجدول الدراسي لمعلم معين - Get Timetable By Teacher Query Handler
    /// </summary>
    public class GetTimetableByTeacherQueryHandler : IRequestHandler<GetTimetableByTeacherQuery, List<TimetablePeriodDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetTimetableByTeacherQueryHandler> _logger;

        public GetTimetableByTeacherQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetTimetableByTeacherQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<TimetablePeriodDto>> Handle(GetTimetableByTeacherQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("بدء عملية جلب الجدول الدراسي للمعلم: {TeacherId}", request.TeacherId);

                var repository = _unitOfWork.Repository<TimetablePeriod>();
                var allPeriods = await repository.FindAsync(p => p.TeacherId == request.TeacherId);
                var query = allPeriods.AsQueryable();

                // فلترة حسب اليوم
                if (!string.IsNullOrEmpty(request.DayOfWeek))
                {
                    query = query.Where(p => p.DayOfWeek == request.DayOfWeek);
                }

                // الترتيب حسب اليوم ورقم الحصة
                var periods = query.OrderBy(p => p.DayOfWeek).ThenBy(p => p.PeriodNumber).ToList();
                var periodDtos = _mapper.Map<List<TimetablePeriodDto>>(periods);

                _logger.LogInformation("تم جلب {Count} حصة دراسية للمعلم: {TeacherId}", periodDtos.Count, request.TeacherId);

                return periodDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب الجدول الدراسي للمعلم: {TeacherId}", request.TeacherId);
                throw;
            }
        }
    }

    #endregion
}
