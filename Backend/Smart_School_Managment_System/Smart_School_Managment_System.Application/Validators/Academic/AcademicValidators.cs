using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Academic;
using System;

namespace Smart_School_Managment_System.Application.Validators.Academic
{
    /// <summary>
    /// مدقق صحة أمر إنشاء سنة دراسية جديدة
    /// </summary>
    public class CreateAcademicYearCommandValidator : AbstractValidator<CreateAcademicYearCommand>
    {
        public CreateAcademicYearCommandValidator()
        {
            RuleFor(x => x.YearName)
                .NotEmpty().WithMessage("اسم السنة الدراسية مطلوب")
                .MaximumLength(50).WithMessage("اسم السنة الدراسية يجب ألا يتجاوز 50 حرف")
                .Matches(@"^\d{4}-\d{4}$").WithMessage("صيغة اسم السنة الدراسية غير صحيحة. يجب أن تكون بالشكل: 2025-2026");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("تاريخ بداية السنة الدراسية مطلوب")
                .LessThan(x => x.EndDate).WithMessage("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("تاريخ نهاية السنة الدراسية مطلوب")
                .GreaterThan(x => x.StartDate).WithMessage("تاريخ النهاية يجب أن يكون بعد تاريخ البداية");
        }
    }

    /// <summary>
    /// مدقق صحة أمر إنشاء فصل دراسي جديد
    /// </summary>
    public class CreateSemesterCommandValidator : AbstractValidator<CreateSemesterCommand>
    {
        public CreateSemesterCommandValidator()
        {
            RuleFor(x => x.SemesterName)
                .NotEmpty().WithMessage("اسم الفصل الدراسي مطلوب")
                .MaximumLength(50).WithMessage("اسم الفصل الدراسي يجب ألا يتجاوز 50 حرف");

            RuleFor(x => x.AcademicYearId)
                .GreaterThan(0).WithMessage("معرف السنة الدراسية مطلوب");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("تاريخ بداية الفصل الدراسي مطلوب")
                .LessThan(x => x.EndDate).WithMessage("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("تاريخ نهاية الفصل الدراسي مطلوب")
                .GreaterThan(x => x.StartDate).WithMessage("تاريخ النهاية يجب أن يكون بعد تاريخ البداية");
        }
    }

    /// <summary>
    /// مدقق صحة أمر إنشاء مادة دراسية جديدة
    /// </summary>
    public class CreateSubjectCommandValidator : AbstractValidator<CreateSubjectCommand>
    {
        public CreateSubjectCommandValidator()
        {
            RuleFor(x => x.SubjectName)
                .NotEmpty().WithMessage("اسم المادة مطلوب")
                .MaximumLength(100).WithMessage("اسم المادة يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.SubjectCode)
                .NotEmpty().WithMessage("كود المادة مطلوب")
                .MaximumLength(20).WithMessage("كود المادة يجب ألا يتجاوز 20 حرف")
                .Matches(@"^[A-Z0-9]+$").WithMessage("كود المادة يجب أن يحتوي على أحرف إنجليزية كبيرة وأرقام فقط");

            RuleFor(x => x.Credits)
                .GreaterThan(0).WithMessage("عدد الساعات المعتمدة يجب أن يكون أكبر من صفر")
                .LessThanOrEqualTo(10).WithMessage("عدد الساعات المعتمدة يجب ألا يتجاوز 10");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("وصف المادة يجب ألا يتجاوز 1000 حرف");
        }
    }

    /// <summary>
    /// مدقق صحة أمر إنشاء مرحلة دراسية جديدة
    /// </summary>
    public class CreateGradeCommandValidator : AbstractValidator<CreateGradeCommand>
    {
        public CreateGradeCommandValidator()
        {
            RuleFor(x => x.GradeName)
                .NotEmpty().WithMessage("اسم المرحلة الدراسية مطلوب")
                .MaximumLength(100).WithMessage("اسم المرحلة الدراسية يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.GradeLevel)
                .GreaterThan(0).WithMessage("رقم المرحلة يجب أن يكون أكبر من صفر")
                .LessThanOrEqualTo(12).WithMessage("رقم المرحلة يجب ألا يتجاوز 12");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("وصف المرحلة يجب ألا يتجاوز 500 حرف");
        }
    }

    /// <summary>
    /// مدقق صحة أمر إنشاء صف دراسي جديد
    /// </summary>
    public class CreateClassCommandValidator : AbstractValidator<CreateClassCommand>
    {
        public CreateClassCommandValidator()
        {
            RuleFor(x => x.ClassName)
                .NotEmpty().WithMessage("اسم الصف مطلوب")
                .MaximumLength(100).WithMessage("اسم الصف يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.GradeId)
                .GreaterThan(0).WithMessage("معرف المرحلة الدراسية مطلوب");

            RuleFor(x => x.Capacity)
                .GreaterThan(0).WithMessage("السعة القصوى للصف يجب أن تكون أكبر من صفر")
                .LessThanOrEqualTo(50).WithMessage("السعة القصوى للصف يجب ألا تتجاوز 50 طالب");
        }
    }

    /// <summary>
    /// مدقق صحة أمر إنشاء جدول دراسي جديد
    /// </summary>
    public class CreateTimetableCommandValidator : AbstractValidator<CreateTimetableCommand>
    {
        public CreateTimetableCommandValidator()
        {
            RuleFor(x => x.SectionId)
                .GreaterThan(0).WithMessage("معرف الشعبة مطلوب");

            RuleFor(x => x.AcademicYearId)
                .GreaterThan(0).WithMessage("معرف السنة الدراسية مطلوب");

            RuleFor(x => x.Semester)
                .NotEmpty().WithMessage("الفصل الدراسي مطلوب")
                .MaximumLength(50).WithMessage("الفصل الدراسي يجب ألا يتجاوز 50 حرف");

            RuleFor(x => x.EffectiveFrom)
                .NotEmpty().WithMessage("تاريخ بداية سريان الجدول مطلوب");

            RuleFor(x => x.EffectiveTo)
                .GreaterThan(x => x.EffectiveFrom)
                .When(x => x.EffectiveTo.HasValue)
                .WithMessage("تاريخ نهاية سريان الجدول يجب أن يكون بعد تاريخ البداية");
        }
    }

    /// <summary>
    /// مدقق صحة أمر إنشاء فترة جدول (حصة) جديدة
    /// </summary>
    public class CreateTimetablePeriodCommandValidator : AbstractValidator<CreateTimetablePeriodCommand>
    {
        public CreateTimetablePeriodCommandValidator()
        {
            RuleFor(x => x.TimetableId)
                .GreaterThan(0).WithMessage("معرف الجدول مطلوب");

            RuleFor(x => x.DayOfWeek)
                .NotEmpty().WithMessage("اليوم مطلوب")
                .MaximumLength(20).WithMessage("اليوم يجب ألا يتجاوز 20 حرف");

            RuleFor(x => x.PeriodNumber)
                .GreaterThan(0).WithMessage("رقم الحصة يجب أن يكون أكبر من صفر")
                .LessThanOrEqualTo(10).WithMessage("رقم الحصة يجب ألا يتجاوز 10");

            RuleFor(x => x.SubjectId)
                .GreaterThan(0).WithMessage("معرف المادة مطلوب");

            RuleFor(x => x.TeacherId)
                .GreaterThan(0).WithMessage("معرف المعلم مطلوب");

            RuleFor(x => x.StartTime)
                .NotEmpty().WithMessage("وقت بداية الحصة مطلوب")
                .LessThan(x => x.EndTime).WithMessage("وقت البداية يجب أن يكون قبل وقت النهاية");

            RuleFor(x => x.EndTime)
                .NotEmpty().WithMessage("وقت نهاية الحصة مطلوب")
                .GreaterThan(x => x.StartTime).WithMessage("وقت النهاية يجب أن يكون بعد وقت البداية");

            RuleFor(x => x.Duration)
                .GreaterThan(0).WithMessage("مدة الحصة يجب أن تكون أكبر من صفر")
                .LessThanOrEqualTo(180).WithMessage("مدة الحصة يجب ألا تتجاوز 180 دقيقة");

            RuleFor(x => x.PeriodType)
                .MaximumLength(50).WithMessage("نوع الحصة يجب ألا يتجاوز 50 حرف");

            RuleFor(x => x.RoomNumber)
                .MaximumLength(50).WithMessage("رقم القاعة يجب ألا يتجاوز 50 حرف");
        }
    }
}
