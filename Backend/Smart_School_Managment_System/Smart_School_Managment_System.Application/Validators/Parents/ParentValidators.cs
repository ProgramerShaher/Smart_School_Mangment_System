using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Parents;

namespace Smart_School_Managment_System.Application.Validators.Parents
{
    public class CreateParentCommandValidator : AbstractValidator<CreateParentCommand>
    {
        public CreateParentCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("الاسم الأول مطلوب")
                .MaximumLength(50).WithMessage("الاسم الأول يجب ألا يتجاوز 50 حرفاً");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("اسم العائلة مطلوب")
                .MaximumLength(50).WithMessage("اسم العائلة يجب ألا يتجاوز 50 حرفاً");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("البريد الإلكتروني مطلوب")
                .EmailAddress().WithMessage("البريد الإلكتروني غير صحيح");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("رقم الهاتف مطلوب")
                .Matches(@"^\+?[0-9]{10,15}$").WithMessage("رقم الهاتف غير صحيح");

            RuleFor(x => x.Relationship)
                .NotEmpty().WithMessage("العلاقة بالطالب مطلوبة")
                .MaximumLength(50).WithMessage("العلاقة يجب ألا تتجاوز 50 حرفاً");

            RuleFor(x => x.NationalId)
                .NotEmpty().WithMessage("الرقم الوطني مطلوب")
                .MaximumLength(50).WithMessage("الرقم الوطني يجب ألا يتجاوز 50 حرفاً");
        }
    }

    public class UpdateParentCommandValidator : AbstractValidator<UpdateParentCommand>
    {
        public UpdateParentCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("معرف ولي الأمر غير صحيح");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("الاسم الأول مطلوب")
                .MaximumLength(50).WithMessage("الاسم الأول يجب ألا يتجاوز 50 حرفاً");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("اسم العائلة مطلوب")
                .MaximumLength(50).WithMessage("اسم العائلة يجب ألا يتجاوز 50 حرفاً");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("البريد الإلكتروني مطلوب")
                .EmailAddress().WithMessage("البريد الإلكتروني غير صحيح");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("رقم الهاتف مطلوب")
                .Matches(@"^\+?[0-9]{10,15}$").WithMessage("رقم الهاتف غير صحيح");
        }
    }
}
