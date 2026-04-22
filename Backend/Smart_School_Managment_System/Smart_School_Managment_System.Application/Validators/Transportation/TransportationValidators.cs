using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Transportation;

namespace Smart_School_Managment_System.Application.Validators.Transportation
{
    public class CreateBusCommandValidator : AbstractValidator<CreateBusCommand>
    {
        public CreateBusCommandValidator()
        {
            RuleFor(x => x.BusNumber).NotEmpty().WithMessage("رقم الحافلة مطلوب");
            RuleFor(x => x.PlateNumber).NotEmpty().WithMessage("رقم اللوحة مطلوب");
            RuleFor(x => x.Capacity).GreaterThan(0).WithMessage("السعة يجب أن تكون أكبر من صفر");
            RuleFor(x => x.DriverName).NotEmpty().WithMessage("اسم السائق مطلوب");
        }
    }

    public class CreateRouteCommandValidator : AbstractValidator<CreateRouteCommand>
    {
        public CreateRouteCommandValidator()
        {
            RuleFor(x => x.RouteName).NotEmpty().WithMessage("اسم المسار مطلوب");
            RuleFor(x => x.StartPoint).NotEmpty().WithMessage("نقطة الانطلاق مطلوبة");
            RuleFor(x => x.EndPoint).NotEmpty().WithMessage("نقطة الوصول مطلوبة");
            RuleFor(x => x.CostPerTerm).GreaterThanOrEqualTo(0).WithMessage("التكلفة لا يمكن أن تكون سالبة");
        }
    }

    public class AssignStudentToTransportCommandValidator : AbstractValidator<AssignStudentToTransportCommand>
    {
        public AssignStudentToTransportCommandValidator()
        {
            RuleFor(x => x.StudentId).GreaterThan(0).WithMessage("معرف الطالب مطلوب");
            RuleFor(x => x.BusId).GreaterThan(0).WithMessage("يجب اختيار الحافلة");
            RuleFor(x => x.RouteId).GreaterThan(0).WithMessage("يجب اختيار المسار");
            RuleFor(x => x.StartDate).LessThan(x => x.EndDate).WithMessage("تاريخ البدء يجب أن يكون قبل تاريخ الانتهاء");
        }
    }
}
