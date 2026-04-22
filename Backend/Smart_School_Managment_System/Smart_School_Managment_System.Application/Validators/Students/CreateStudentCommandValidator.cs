using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Students;
using System;

namespace Smart_School_Managment_System.Application.Validators.Students
{
    /// <summary>
    /// Validator for CreateStudentCommand
    /// التحقق من صحة بيانات إنشاء طالب جديد
    /// </summary>
    public class CreateStudentCommandValidator : AbstractValidator<CreateStudentCommand>
    {
        public CreateStudentCommandValidator()
        {
            // ═══════════════════════════════════════════════════════
            // Personal Information Validation
            // ═══════════════════════════════════════════════════════

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("الاسم الأول مطلوب")
                .MaximumLength(100).WithMessage("الاسم الأول يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("الاسم الأخير مطلوب")
                .MaximumLength(100).WithMessage("الاسم الأخير يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("تاريخ الميلاد مطلوب")
                .LessThan(DateTime.Now).WithMessage("تاريخ الميلاد يجب أن يكون في الماضي")
                .GreaterThan(DateTime.Now.AddYears(-25)).WithMessage("عمر الطالب يجب أن يكون أقل من 25 سنة");

            RuleFor(x => x.Gender)
                .Must(g => g == "Male" || g == "Female").WithMessage("الجنس يجب أن يكون Male أو Female")
                .When(g => !string.IsNullOrEmpty(g.Gender));

            // ═══════════════════════════════════════════════════════
            // Contact Information Validation
            // ═══════════════════════════════════════════════════════

            RuleFor(x => x.Phone)
                .Matches(@"^05\d{8}$").WithMessage("رقم الجوال يجب أن يبدأ بـ 05 ويتكون من 10 أرقام")
                .When(x => !string.IsNullOrEmpty(x.Phone));

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("البريد الإلكتروني غير صالح")
                .When(x => !string.IsNullOrEmpty(x.Email));

            // ═══════════════════════════════════════════════════════
            // Identity Documents Validation (Conditional)
            // التحقق الشرطي من وثائق الهوية
            // 
            // Business Rule:
            // يجب توفر واحد على الأقل من:
            // - الهوية الوطنية (NationalId)
            // - جواز السفر (PassportNumber)
            // - شهادة الميلاد (BirthCertificateNumber)
            // ═══════════════════════════════════════════════════════

            RuleFor(x => x)
                .Must(x => !string.IsNullOrWhiteSpace(x.NationalId) ||
                          !string.IsNullOrWhiteSpace(x.PassportNumber) ||
                          !string.IsNullOrWhiteSpace(x.BirthCertificateNumber))
                .WithMessage("يجب توفر واحد على الأقل من: الهوية الوطنية، جواز السفر، أو شهادة الميلاد")
                .WithName("IdentityDocuments");

            // National ID Validation (when provided)
            RuleFor(x => x.NationalId)
                .Length(10).WithMessage("رقم الهوية الوطنية يجب أن يتكون من 10 أرقام")
                .Matches(@"^\d{10}$").WithMessage("رقم الهوية الوطنية يجب أن يحتوي على أرقام فقط")
                .When(x => !string.IsNullOrWhiteSpace(x.NationalId));

            // Passport Number Validation (when provided)
            RuleFor(x => x.PassportNumber)
                .MaximumLength(50).WithMessage("رقم جواز السفر يجب ألا يتجاوز 50 حرف")
                .When(x => !string.IsNullOrWhiteSpace(x.PassportNumber));

            // Birth Certificate Validation (when provided)
            RuleFor(x => x.BirthCertificateNumber)
                .MaximumLength(100).WithMessage("رقم شهادة الميلاد يجب ألا يتجاوز 100 حرف")
                .When(x => !string.IsNullOrWhiteSpace(x.BirthCertificateNumber));

            // ═══════════════════════════════════════════════════════
            // Academic Information Validation
            // ═══════════════════════════════════════════════════════

            RuleFor(x => x.AdmissionDate)
                .NotEmpty().WithMessage("تاريخ القبول مطلوب")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("تاريخ القبول لا يمكن أن يكون في المستقبل");

            // ═══════════════════════════════════════════════════════
            // Parent Information Validation
            // ═══════════════════════════════════════════════════════

            // ═══════════════════════════════════════════════════════
            // Parent Information Validation
            // ═══════════════════════════════════════════════════════

            RuleFor(x => x.Parent)
                .NotNull().WithMessage("بيانات ولي الأمر مطلوبة لاستكمال عملية التسجيل")
                .SetValidator(new CreateParentDtoValidator());

            // ═══════════════════════════════════════════════════════
            // Academic Placement Validation
            // ═══════════════════════════════════════════════════════

            RuleFor(x => x.AcademicYearId)
                .GreaterThan(0).WithMessage("يجب تحديد السنة الدراسية");

            RuleFor(x => x.SectionId)
                .GreaterThan(0).WithMessage("يجب تحديد الشعبة");

            // ═══════════════════════════════════════════════════════
            // Financial Information Validation
            // ═══════════════════════════════════════════════════════

            RuleFor(x => x.FeePlanId)
                .GreaterThan(0).WithMessage("يجب تحديد الخطة المالية");
        }
    }

    /// <summary>
    /// Validator for CreateParentDto
    /// التحقق من صحة بيانات ولي الأمر
    /// </summary>
    public class CreateParentDtoValidator : AbstractValidator<Application.DTOs.Students.CreateParentDto>
    {
        public CreateParentDtoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("اسم ولي الأمر الأول مطلوب")
                .MaximumLength(100).WithMessage("الاسم الأول يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("اسم ولي الأمر الأخير مطلوب")
                .MaximumLength(100).WithMessage("الاسم الأخير يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.Phone)
                .Matches(@"^05\d{8}$").WithMessage("رقم الجوال يجب أن يبدأ بـ 05 ويتكون من 10 أرقام")
                .When(x => !string.IsNullOrEmpty(x.Phone));

            // الحل الصحيح: ضع القاعدة أولاً ثم الشرط
            RuleFor(x => x.Relationship)
                .NotEmpty()
                .WithMessage("يجب تحديد صلة القرابة")
                .When(x => !string.IsNullOrEmpty(x.Email));
        }
    }
}
