using AutoMapper;
using Microsoft.Extensions.Logging;
using Smart_School_Managment_System.Application.DTOs.Students;
using Smart_School_Managment_System.Application.Interfaces;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Enums;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Infrastructure.Services
{
    /// <summary>
    /// خدمة ترقية ونقل الطلاب
    /// Student Promotion and Transfer Service
    /// </summary>
    public class PromotionService : IPromotionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<PromotionService> _logger;

        public PromotionService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<PromotionService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<EnrollmentDto> PromoteStudentAsync(
            int studentId,
            int targetSectionId,
            int targetAcademicYearId,
            string? notes = null)
        {
            try
            {
                _logger.LogInformation("🎓 بدء ترقية الطالب {StudentId} إلى الشعبة {SectionId}",
                    studentId, targetSectionId);

                // 1. Get current active enrollment
                var enrollmentRepo = _unitOfWork.Repository<Enrollment>();
                var allEnrollments = await enrollmentRepo.GetAllAsync();
                var currentEnrollment = allEnrollments
                    .FirstOrDefault(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Active);

                if (currentEnrollment == null)
                {
                    throw new InvalidOperationException($"لا يوجد تسجيل نشط للطالب {studentId}");
                }

                // 2. Validate target section capacity
                var sectionRepo = _unitOfWork.Repository<Section>();
                var targetSection = await sectionRepo.GetByIdAsync(targetSectionId);
                if (targetSection == null)
                {
                    throw new InvalidOperationException($"الشعبة {targetSectionId} غير موجودة");
                }

                if (targetSection.IsFull)
                {
                    throw new InvalidOperationException($"الشعبة {targetSection.SectionName} ممتلئة");
                }

                // 3. Validate target academic year
                var yearRepo = _unitOfWork.Repository<AcademicYear>();
                var targetYear = await yearRepo.GetByIdAsync(targetAcademicYearId);
                if (targetYear == null)
                {
                    throw new InvalidOperationException($"السنة الدراسية {targetAcademicYearId} غير موجودة");
                }

                // 4. Close current enrollment (mark as Promoted)
                currentEnrollment.Status = EnrollmentStatus.Promoted;
                currentEnrollment.CompletionDate = DateTime.UtcNow;
                currentEnrollment.Notes = notes ?? "تمت الترقية للسنة الدراسية التالية";

                await _unitOfWork.SaveChangesAsync();

                // 5. Create new enrollment in target section/year
                var newEnrollment = new Enrollment
                {
                    StudentId = studentId,
                    SectionId = targetSectionId,
                    AcademicYearId = targetAcademicYearId,
                    EnrollmentDate = DateTime.UtcNow,
                    Status = EnrollmentStatus.Active,
                    Notes = $"ترقية من الشعبة {currentEnrollment.SectionId}"
                };

                await enrollmentRepo.AddAsync(newEnrollment);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("✅ تمت ترقية الطالب {StudentId} بنجاح", studentId);

                return _mapper.Map<EnrollmentDto>(newEnrollment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ خطأ أثناء ترقية الطالب {StudentId}", studentId);
                throw;
            }
        }

        public async Task<List<EnrollmentDto>> PromoteSectionAsync(
            int sourceSectionId,
            int targetGradeId,
            int targetAcademicYearId)
        {
            try
            {
                _logger.LogInformation("🎓 بدء ترقية جماعية للشعبة {SectionId}", sourceSectionId);

                var results = new List<EnrollmentDto>();

                // Get all active enrollments in source section
                var enrollmentRepo = _unitOfWork.Repository<Enrollment>();
                var allEnrollments = await enrollmentRepo.GetAllAsync();
                var activeEnrollments = allEnrollments
                    .Where(e => e.SectionId == sourceSectionId && e.Status == EnrollmentStatus.Active)
                    .ToList();

                if (!activeEnrollments.Any())
                {
                    _logger.LogWarning("⚠️ لا توجد تسجيلات نشطة في الشعبة {SectionId}", sourceSectionId);
                    return results;
                }

                // Get first available section in target grade
                var sectionRepo = _unitOfWork.Repository<Section>();
                var allSections = await sectionRepo.GetAllAsync();
                var targetSection = allSections
                    .FirstOrDefault(s => s.ClassId == targetGradeId && !s.IsFull);

                if (targetSection == null)
                {
                    throw new InvalidOperationException($"لا توجد شعبة متاحة في الصف {targetGradeId}");
                }

                // Promote each student
                foreach (var enrollment in activeEnrollments)
                {
                    var result = await PromoteStudentAsync(
                        (int)enrollment.StudentId,
                        (int)targetSection.Id,
                        targetAcademicYearId,
                        "ترقية جماعية");

                    results.Add(result);
                }

                _logger.LogInformation("✅ تمت ترقية {Count} طالب بنجاح", results.Count);

                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ خطأ أثناء الترقية الجماعية للشعبة {SectionId}", sourceSectionId);
                throw;
            }
        }

        public async Task<EnrollmentDto> TransferStudentAsync(
            int studentId,
            int targetSectionId,
            string? notes = null)
        {
            try
            {
                _logger.LogInformation("🔄 بدء نقل الطالب {StudentId} إلى الشعبة {SectionId}",
                    studentId, targetSectionId);

                // Get current active enrollment
                var enrollmentRepo = _unitOfWork.Repository<Enrollment>();
                var allEnrollments = await enrollmentRepo.GetAllAsync();
                var currentEnrollment = allEnrollments
                    .FirstOrDefault(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Active);

                if (currentEnrollment == null)
                {
                    throw new InvalidOperationException($"لا يوجد تسجيل نشط للطالب {studentId}");
                }

                // Validate target section
                var sectionRepo = _unitOfWork.Repository<Section>();
                var targetSection = await sectionRepo.GetByIdAsync(targetSectionId);
                if (targetSection == null || targetSection.IsFull)
                {
                    throw new InvalidOperationException("الشعبة المستهدفة غير متاحة أو ممتلئة");
                }

                // Close current enrollment (mark as Transferred)
                currentEnrollment.Status = EnrollmentStatus.Transferred;
                currentEnrollment.CompletionDate = DateTime.UtcNow;
                currentEnrollment.Notes = notes ?? "تم النقل لشعبة أخرى";

                await _unitOfWork.SaveChangesAsync();

                // Create new enrollment in same year, different section
                var newEnrollment = new Enrollment
                {
                    StudentId = studentId,
                    SectionId = targetSectionId,
                    AcademicYearId = currentEnrollment.AcademicYearId,
                    EnrollmentDate = DateTime.UtcNow,
                    Status = EnrollmentStatus.Active,
                    Notes = $"نقل من الشعبة {currentEnrollment.SectionId}"
                };

                await enrollmentRepo.AddAsync(newEnrollment);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("✅ تم نقل الطالب {StudentId} بنجاح", studentId);

                return _mapper.Map<EnrollmentDto>(newEnrollment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ خطأ أثناء نقل الطالب {StudentId}", studentId);
                throw;
            }
        }
    }
}
