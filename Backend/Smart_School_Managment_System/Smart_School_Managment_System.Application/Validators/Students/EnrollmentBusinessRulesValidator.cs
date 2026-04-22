using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Students;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Enums;
using Smart_School_Managment_System.Core.Interfaces;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Validators.Students
{
    /// <summary>
    /// Validator for Enrollment Business Rules
    /// التحقق من قواعد العمل الخاصة بالتسجيل
    /// </summary>
    public class EnrollmentBusinessRulesValidator : AbstractValidator<Enrollment>
    {
        private readonly IUnitOfWork _unitOfWork;

        public EnrollmentBusinessRulesValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            // ═══════════════════════════════════════════════════════
            // Rule 1: Section Capacity Validation
            // لا يمكن تسجيل طالب في شعبة ممتلئة
            // ═══════════════════════════════════════════════════════

            RuleFor(x => x.SectionId)
                .MustAsync(async (sectionId, cancellation) =>
                {
                    var sectionRepo = _unitOfWork.Repository<Section>();
                    var section = await sectionRepo.GetByIdAsync((int)sectionId);
                    return section != null && !section.IsFull;
                })
                .WithMessage("الشعبة ممتلئة - لا يمكن تسجيل المزيد من الطلاب");

            // ═══════════════════════════════════════════════════════
            // Rule 2: Active Academic Year Only
            // لا يمكن التسجيل في سنة دراسية غير نشطة
            // ═══════════════════════════════════════════════════════

            RuleFor(x => x.AcademicYearId)
                .MustAsync(async (yearId, cancellation) =>
                {
                    var yearRepo = _unitOfWork.Repository<AcademicYear>();
                    var year = await yearRepo.GetByIdAsync((int)yearId);
                    return year?.IsCurrent == true;
                })
                .WithMessage("لا يمكن التسجيل في سنة دراسية غير نشطة");

            // ═══════════════════════════════════════════════════════
            // Rule 3: No Duplicate Active Enrollment
            // الطالب لا يمكن أن يملك أكثر من تسجيل نشط في نفس السنة
            // ═══════════════════════════════════════════════════════

            RuleFor(x => x)
                .MustAsync(async (enrollment, cancellation) =>
                {
                    var enrollmentRepo = _unitOfWork.Repository<Enrollment>();
                    var allEnrollments = await enrollmentRepo.GetAllAsync();
                    
                    var existingActive = allEnrollments
                        .Where(e => e.StudentId == enrollment.StudentId
                                 && e.AcademicYearId == enrollment.AcademicYearId
                                 && e.Status == EnrollmentStatus.Active
                                 && e.Id != enrollment.Id) // Exclude current enrollment if updating
                        .Any();

                    return !existingActive;
                })
                .WithMessage("الطالب لديه تسجيل نشط بالفعل في هذه السنة الدراسية");
        }
    }
}
