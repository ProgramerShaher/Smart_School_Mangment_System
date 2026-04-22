using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Students;
using System;

namespace Smart_School_Managment_System.Application.Validators.Students
{
    /// <summary>
    /// قواعد التحقق من صحة بيانات تحديث طالب - Update Student Command Validator
    /// يستخدم FluentValidation لتطبيق قواعد التحقق
    /// يتم تنفيذه تلقائياً قبل تنفيذ Handler
    /// </summary>
    public class UpdateStudentCommandValidator : AbstractValidator<UpdateStudentCommand>
    {
        public UpdateStudentCommandValidator()
        {
            // ═══════════════════════════════════════════════════════
            // المعرف - ID
            // ═══════════════════════════════════════════════════════
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("المعرف يجب أن يكون أكبر من صفر");

            // ═══════════════════════════════════════════════════════
            // الاسم الأول - First Name
            // ═══════════════════════════════════════════════════════
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("الاسم الأول مطلوب")
                .MinimumLength(2).WithMessage("الاسم الأول يجب أن يكون على الأقل حرفين")
                .MaximumLength(100).WithMessage("الاسم الأول يجب ألا يتجاوز 100 حرف");

            // ═══════════════════════════════════════════════════════
            // اسم العائلة - Last Name
            // ═══════════════════════════════════════════════════════
            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("اسم العائلة مطلوب")
                .MinimumLength(2).WithMessage("اسم العائلة يجب أن يكون على الأقل حرفين")
                .MaximumLength(100).WithMessage("اسم العائلة يجب ألا يتجاوز 100 حرف");

            // ═══════════════════════════════════════════════════════
            // تاريخ الميلاد - Date of Birth
            // ═══════════════════════════════════════════════════════
            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("تاريخ الميلاد مطلوب")
                .LessThan(DateTime.Now).WithMessage("تاريخ الميلاد يجب أن يكون في الماضي")
                .Must(BeValidAge).WithMessage("عمر الطالب يجب أن يكون بين 3 و 25 سنة");

            // ═══════════════════════════════════════════════════════
            // الجنس - Gender
            // ═══════════════════════════════════════════════════════
            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("الجنس مطلوب")
                .Must(BeValidGender).WithMessage("الجنس يجب أن يكون 'ذكر' أو 'أنثى'");

            // ═══════════════════════════════════════════════════════
            // البريد الإلكتروني - Email (اختياري)
            // ═══════════════════════════════════════════════════════
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("صيغة البريد الإلكتروني غير صحيحة")
                .When(x => !string.IsNullOrEmpty(x.Email));

            // ═══════════════════════════════════════════════════════
            // رقم الهاتف - Phone
            // ═══════════════════════════════════════════════════════
            RuleFor(x => x.Phone)
                .Matches(@"^05\d{8}$").WithMessage("رقم الهاتف يجب أن يبدأ بـ 05 ويتكون من 10 أرقام")
                .When(x => !string.IsNullOrEmpty(x.Phone));

            // ═══════════════════════════════════════════════════════
            // فصيلة الدم - Blood Group (اختياري)
            // ═══════════════════════════════════════════════════════
            RuleFor(x => x.BloodGroup)
                .MaximumLength(10).WithMessage("فصيلة الدم يجب ألا تتجاوز 10 أحرف")
                .When(x => !string.IsNullOrEmpty(x.BloodGroup));

            // ═══════════════════════════════════════════════════════
            // الملاحظات الطبية - Medical Notes (اختياري)
            // ═══════════════════════════════════════════════════════
            RuleFor(x => x.MedicalNotes)
                .MaximumLength(1000).WithMessage("الملاحظات الطبية يجب ألا تتجاوز 1000 حرف")
                .When(x => !string.IsNullOrEmpty(x.MedicalNotes));
        }

        /// <summary>
        /// التحقق من أن عمر الطالب بين 3 و 25 سنة
        /// </summary>
        private bool BeValidAge(DateTime dateOfBirth)
        {
            var age = DateTime.Now.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > DateTime.Now.AddYears(-age)) age--;
            return age >= 3 && age <= 25;
        }

        /// <summary>
        /// التحقق من أن الجنس هو "ذكر" أو "أنثى"
        /// </summary>
        private bool BeValidGender(string gender)
        {
            if (string.IsNullOrEmpty(gender)) return false;
            return gender == "ذكر" || gender == "أنثى" || 
                   gender.ToLower() == "male" || gender.ToLower() == "female";
        }
    }
}
