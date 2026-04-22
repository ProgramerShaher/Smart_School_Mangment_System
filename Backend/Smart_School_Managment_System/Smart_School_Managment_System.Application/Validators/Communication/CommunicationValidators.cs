using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Communication;

namespace Smart_School_Managment_System.Application.Validators.Communication
{
    public class SendNotificationCommandValidator : AbstractValidator<SendNotificationCommand>
    {
        public SendNotificationCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("عنوان الإشعار مطلوب");
            RuleFor(x => x.Message).NotEmpty().WithMessage("نص الإشعار مطلوب");
            RuleFor(x => x.Type).NotEmpty().WithMessage("نوع الإشعار مطلوب");
        }
    }

    public class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
    {
        public SendMessageCommandValidator()
        {
            RuleFor(x => x.ReceiverId).GreaterThan(0).WithMessage("معرف المستقبل مطلوب");
            RuleFor(x => x.Subject).NotEmpty().WithMessage("موضوع الرسالة مطلوب");
            RuleFor(x => x.Content).NotEmpty().WithMessage("محتوى الرسالة مطلوب");
        }
    }
}
