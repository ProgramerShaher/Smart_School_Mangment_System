using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Students;

namespace Smart_School_Managment_System.Application.Validators.Students
{
    /// <summary>
    /// مُدقق صحة أمر تسجيل الطالب في شعبة
    /// </summary>
    public class EnrollStudentCommandValidator : AbstractValidator<EnrollStudentInClassCommand>
    {
        public EnrollStudentCommandValidator()
        {
            RuleFor(x => x.StudentId)
                .GreaterThan(0)
                .WithMessage("معرف الطالب مطلوب ويجب أن يكون أكبر من صفر");

            RuleFor(x => x.SectionId)
                .GreaterThan(0)
                .WithMessage("معرف الشعبة مطلوب ويجب أن يكون أكبر من صفر");

            RuleFor(x => x.AcademicYearId)
                .GreaterThan(0)
                .WithMessage("معرف السنة الدراسية مطلوب ويجب أن يكون أكبر من صفر");
        }
    }
}
