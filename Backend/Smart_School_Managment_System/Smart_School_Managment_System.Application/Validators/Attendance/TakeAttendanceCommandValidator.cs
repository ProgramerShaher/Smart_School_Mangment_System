using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Attendance;

namespace Smart_School_Managment_System.Application.Validators.Attendance
{
    /// <summary>
    /// مُدقق صحة أمر تسجيل الحضور
    /// </summary>
    public class TakeAttendanceCommandValidator : AbstractValidator<TakeAttendanceCommand>
    {
        public TakeAttendanceCommandValidator()
        {
            RuleFor(x => x.Date)
                .NotEmpty()
                .WithMessage("تاريخ الحضور مطلوب")
                .LessThanOrEqualTo(System.DateTime.UtcNow.Date.AddDays(1))
                .WithMessage("لا يمكن تسجيل حضور لتاريخ مستقبلي");

            RuleFor(x => x.Attendees)
                .NotNull()
                .WithMessage("قائمة الطلاب مطلوبة")
                .NotEmpty()
                .WithMessage("يجب تحديد طالب واحد على الأقل");

            RuleForEach(x => x.Attendees).ChildRules(attendee =>
            {
                attendee.RuleFor(a => a.StudentId)
                    .GreaterThan(0)
                    .WithMessage("معرف الطالب غير صحيح");

                attendee.RuleFor(a => a.Status)
                    .NotEmpty()
                    .WithMessage("حالة الحضور مطلوبة")
                    .Must(status => new[] { "Present", "حاضر", "Absent", "غائب", "Late", "متأخر", "Excused", "غياب بعذر" }.Contains(status))
                    .WithMessage("حالة الحضور غير صحيحة. القيم المسموحة: Present, Absent, Late, Excused");
            });
        }
    }
}
