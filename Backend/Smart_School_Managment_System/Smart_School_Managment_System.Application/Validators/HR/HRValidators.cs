using FluentValidation;
using Smart_School_Managment_System.Application.Commands.HR;
using System;

namespace Smart_School_Managment_System.Application.Validators.HR
{
    public class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
    {
        public CreateDepartmentCommandValidator()
        {
            RuleFor(x => x.DepartmentName)
                .NotEmpty().WithMessage("اسم القسم مطلوب")
                .MaximumLength(100).WithMessage("اسم القسم يجب ألا يتجاوز 100 حرف");
        }
    }

    public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
    {
        public CreateEmployeeCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("الاسم الأول مطلوب")
                .MaximumLength(100).WithMessage("الاسم الأول يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("اسم العائلة مطلوب")
                .MaximumLength(100).WithMessage("اسم العائلة يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("البريد الإلكتروني مطلوب")
                .EmailAddress().WithMessage("البريد الإلكتروني غير صحيح");

            RuleFor(x => x.EmployeeNumber)
                .NotEmpty().WithMessage("رقم الموظف مطلوب")
                .MaximumLength(50).WithMessage("رقم الموظف يجب ألا يتجاوز 50 حرف");

            RuleFor(x => x.Position)
                .NotEmpty().WithMessage("المنصب مطلوب");

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0).WithMessage("القسم مطلوب");

            RuleFor(x => x.HireDate)
                .LessThanOrEqualTo(DateTime.Today).WithMessage("تاريخ التوظيف لا يمكن أن يكون في المستقبل");
        }
    }

    public class CreateSalaryCommandValidator : AbstractValidator<CreateSalaryCommand>
    {
        public CreateSalaryCommandValidator()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0).WithMessage("معرف الموظف غير صحيح");

            RuleFor(x => x.BasicSalary)
                .GreaterThan(0).WithMessage("الراتب الأساسي يجب أن يكون أكبر من صفر");

            RuleFor(x => x.Allowances)
                .GreaterThanOrEqualTo(0).WithMessage("البدلات يجب أن تكون صفر أو أكبر");

            RuleFor(x => x.Deductions)
                .GreaterThanOrEqualTo(0).WithMessage("الاستقطاعات يجب أن تكون صفر أو أكبر");
        }
    }

    public class GeneratePayrollCommandValidator : AbstractValidator<GeneratePayrollCommand>
    {
        public GeneratePayrollCommandValidator()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0).WithMessage("معرف الموظف غير صحيح");

            RuleFor(x => x.Month)
                .InclusiveBetween(1, 12).WithMessage("الشهر يجب أن يكون بين 1 و 12");

            RuleFor(x => x.Year)
                .GreaterThan(2000).WithMessage("السنة غير صحيحة");
        }
    }

    public class CreateLeaveRequestCommandValidator : AbstractValidator<CreateLeaveRequestCommand>
    {
        public CreateLeaveRequestCommandValidator()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0).WithMessage("معرف الموظف غير صحيح");

            RuleFor(x => x.LeaveType)
                .NotEmpty().WithMessage("نوع الإجازة مطلوب");

            RuleFor(x => x.StartDate)
                .GreaterThanOrEqualTo(DateTime.Today).WithMessage("تاريخ البداية يجب أن يكون اليوم أو في المستقبل");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate).WithMessage("تاريخ النهاية يجب أن يكون بعد تاريخ البداية");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("سبب الإجازة مطلوب")
                .MaximumLength(500).WithMessage("سبب الإجازة يجب ألا يتجاوز 500 حرف");
        }
    }

    public class TakeEmployeeAttendanceCommandValidator : AbstractValidator<TakeEmployeeAttendanceCommand>
    {
        public TakeEmployeeAttendanceCommandValidator()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0).WithMessage("معرف الموظف غير صحيح");

            RuleFor(x => x.Date)
                .LessThanOrEqualTo(DateTime.Today).WithMessage("التاريخ لا يمكن أن يكون في المستقبل");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("حالة الحضور مطلوبة");
        }
    }
}
