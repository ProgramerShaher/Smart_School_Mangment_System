using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Fees;
using System;

namespace Smart_School_Managment_System.Application.Validators.Fees
{
    public class CreateFeeTypeCommandValidator : AbstractValidator<CreateFeeTypeCommand>
    {
        public CreateFeeTypeCommandValidator()
        {
            RuleFor(x => x.FeeTypeName)
                .NotEmpty().WithMessage("اسم نوع الرسوم مطلوب")
                .MaximumLength(100).WithMessage("اسم نوع الرسوم يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("المبلغ يجب أن يكون أكبر من صفر");

            RuleFor(x => x.Frequency)
                .NotEmpty().WithMessage("تكرار الرسوم مطلوب")
                .Must(f => new[] { "Monthly", "Quarterly", "Yearly", "OneTime" }.Contains(f))
                .WithMessage("تكرار الرسوم غير صحيح");
        }
    }

    public class AssignFeeToStudentCommandValidator : AbstractValidator<AssignFeeToStudentCommand>
    {
        public AssignFeeToStudentCommandValidator()
        {
            RuleFor(x => x.StudentId)
                .GreaterThan(0).WithMessage("معرف الطالب غير صحيح");

            RuleFor(x => x.FeeTypeId)
                .GreaterThan(0).WithMessage("معرف نوع الرسوم غير صحيح");

            RuleFor(x => x.AcademicYearId)
                .GreaterThan(0).WithMessage("معرف السنة الدراسية غير صحيح");

            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.Today).WithMessage("تاريخ الاستحقاق يجب أن يكون في المستقبل");

            RuleFor(x => x.Discount)
                .GreaterThanOrEqualTo(0).WithMessage("الخصم يجب أن يكون صفر أو أكبر");
        }
    }

    public class AssignFeeToGradeCommandValidator : AbstractValidator<AssignFeeToGradeCommand>
    {
        public AssignFeeToGradeCommandValidator()
        {
            RuleFor(x => x.GradeId)
                .GreaterThan(0).WithMessage("معرف الصف الدراسي غير صحيح");

            RuleFor(x => x.FeeTypeId)
                .GreaterThan(0).WithMessage("معرف نوع الرسوم غير صحيح");

            RuleFor(x => x.AcademicYearId)
                .GreaterThan(0).WithMessage("معرف السنة الدراسية غير صحيح");

            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.Today).WithMessage("تاريخ الاستحقاق يجب أن يكون في المستقبل");

            RuleFor(x => x.DefaultDiscount)
                .GreaterThanOrEqualTo(0).WithMessage("الخصم الافتراضي يجب أن يكون صفر أو أكبر");
        }
    }

    public class RecordPaymentCommandValidator : AbstractValidator<RecordPaymentCommand>
    {
        public RecordPaymentCommandValidator()
        {
            RuleFor(x => x.StudentFeeId)
                .GreaterThan(0).WithMessage("معرف رسوم الطالب غير صحيح");

            RuleFor(x => x.AmountPaid)
                .GreaterThan(0).WithMessage("المبلغ المدفوع يجب أن يكون أكبر من صفر");

            RuleFor(x => x.PaymentMethod)
                .NotEmpty().WithMessage("طريقة الدفع مطلوبة")
                .Must(m => new[] { "Cash", "Card", "BankTransfer", "Cheque" }.Contains(m))
                .WithMessage("طريقة الدفع غير صحيحة");

            RuleFor(x => x.PaymentDate)
                .LessThanOrEqualTo(DateTime.Today).WithMessage("تاريخ الدفع لا يمكن أن يكون في المستقبل");
        }
    }

    public class ApplyDiscountCommandValidator : AbstractValidator<ApplyDiscountCommand>
    {
        public ApplyDiscountCommandValidator()
        {
            RuleFor(x => x.StudentFeeId)
                .GreaterThan(0).WithMessage("معرف رسوم الطالب غير صحيح");

            RuleFor(x => x.DiscountAmount)
                .GreaterThan(0).WithMessage("مبلغ الخصم يجب أن يكون أكبر من صفر");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("سبب الخصم مطلوب")
                .MaximumLength(500).WithMessage("سبب الخصم يجب ألا يتجاوز 500 حرف");
        }
    }
}
