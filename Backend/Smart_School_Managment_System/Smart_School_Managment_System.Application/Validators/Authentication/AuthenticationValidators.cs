using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Authentication;

namespace Smart_School_Managment_System.Application.Validators.Authentication
{
    /// <summary>
    /// قواعد التحقق من صحة بيانات تسجيل مستخدم جديد
    /// </summary>
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("اسم المستخدم مطلوب")
                .MinimumLength(3).WithMessage("اسم المستخدم يجب أن يكون على الأقل 3 أحرف")
                .MaximumLength(50).WithMessage("اسم المستخدم يجب ألا يتجاوز 50 حرف")
                .Matches("^[a-zA-Z0-9_]+$").WithMessage("اسم المستخدم يجب أن يحتوي على أحرف وأرقام و _ فقط");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("البريد الإلكتروني مطلوب")
                .EmailAddress().WithMessage("صيغة البريد الإلكتروني غير صحيحة")
                .MaximumLength(100).WithMessage("البريد الإلكتروني يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("كلمة المرور مطلوبة")
                .MinimumLength(6).WithMessage("كلمة المرور يجب أن تكون على الأقل 6 أحرف")
                .Matches("[A-Z]").WithMessage("كلمة المرور يجب أن تحتوي على حرف كبير واحد على الأقل")
                .Matches("[a-z]").WithMessage("كلمة المرور يجب أن تحتوي على حرف صغير واحد على الأقل")
                .Matches("[0-9]").WithMessage("كلمة المرور يجب أن تحتوي على رقم واحد على الأقل");

            RuleFor(x => x.Phone)
                .Matches(@"^05\d{8}$").WithMessage("رقم الهاتف يجب أن يبدأ بـ 05 ويتكون من 10 أرقام")
                .When(x => !string.IsNullOrEmpty(x.Phone));
        }
    }

    /// <summary>
    /// قواعد التحقق من صحة بيانات تسجيل الدخول
    /// </summary>
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.UsernameOrEmail)
                .NotEmpty().WithMessage("اسم المستخدم أو البريد الإلكتروني مطلوب");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("كلمة المرور مطلوبة");
        }
    }
}
