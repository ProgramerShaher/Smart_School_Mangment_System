using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Library;

namespace Smart_School_Managment_System.Application.Validators.Library
{
    public class CreateBookCommandValidator : AbstractValidator<CreateBookCommand>
    {
        public CreateBookCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("عنوان الكتاب مطلوب")
                .MaximumLength(200).WithMessage("عنوان الكتاب يجب أن لا يتجاوز 200 حرف");

            RuleFor(x => x.Author)
                .NotEmpty().WithMessage("اسم المؤلف مطلوب");

            RuleFor(x => x.ISBN)
                .Matches(@"^(?=(?:\D*\d){10}(?:(?:\D*\d){3})?$)[\d-]+$")
                .When(x => !string.IsNullOrEmpty(x.ISBN))
                .WithMessage("صيغة ISBN غير صحيحة");

            RuleFor(x => x.PublicationYear)
                .GreaterThan(1800).WithMessage("سنة النشر غير صحيحة")
                .LessThanOrEqualTo(System.DateTime.Now.Year + 1).WithMessage("سنة النشر لا يمكن أن تكون في المستقبل البعيد");
        }
    }

    public class AddBookCopyCommandValidator : AbstractValidator<AddBookCopyCommand>
    {
        public AddBookCopyCommandValidator()
        {
            RuleFor(x => x.BookId).GreaterThan(0).WithMessage("معرف الكتاب مطلوب");
            RuleFor(x => x.CopyNumber).NotEmpty().WithMessage("رقم النسخة مطلوب");
        }
    }

    public class CheckoutBookCommandValidator : AbstractValidator<CheckoutBookCommand>
    {
        public CheckoutBookCommandValidator()
        {
            RuleFor(x => x.BookCopyId).GreaterThan(0).WithMessage("يجب تحديد نسخة الكتاب");
            RuleFor(x => x.StudentId).GreaterThan(0).WithMessage("يجب تحديد الطالب");
            RuleFor(x => x.DueDate)
                .GreaterThan(System.DateTime.UtcNow).WithMessage("تاريخ الإرجاع يجب أن يكون في المستقبل");
        }
    }

    public class ReturnBookCommandValidator : AbstractValidator<ReturnBookCommand>
    {
        public ReturnBookCommandValidator()
        {
            RuleFor(x => x.LoanId).GreaterThan(0).WithMessage("رقم الاستعارة مطلوب");
            RuleFor(x => x.ReturnDate)
                .LessThanOrEqualTo(System.DateTime.UtcNow.AddDays(1)).WithMessage("تاريخ الإرجاع لا يمكن أن يكون في المستقبل");
        }
    }
}
