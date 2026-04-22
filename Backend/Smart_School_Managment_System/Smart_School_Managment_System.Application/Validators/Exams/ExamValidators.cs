using FluentValidation;
using Smart_School_Managment_System.Application.Commands.Exams;

namespace Smart_School_Managment_System.Application.Validators.Exams
{
    public class CreateExamTypeValidator : AbstractValidator<CreateExamTypeCommand>
    {
        public CreateExamTypeValidator()
        {
            RuleFor(x => x.TypeName)
                .NotEmpty().WithMessage("اسم نوع الامتحان مطلوب")
                .MaximumLength(50).WithMessage("اسم نوع الامتحان يجب ألا يتجاوز 50 حرف");

            RuleFor(x => x.TypeNameAr)
                .NotEmpty().WithMessage("الاسم العربي مطلوب")
                .MaximumLength(50).WithMessage("الاسم العربي يجب ألا يتجاوز 50 حرف");

            RuleFor(x => x.WeightPercentage)
                .InclusiveBetween(1, 100).WithMessage("الوزن النسبي يجب أن يكون بين 1 و 100");
        }
    }

    public class CreateExamSetupValidator : AbstractValidator<CreateExamSetupCommand>
    {
        public CreateExamSetupValidator()
        {
            RuleFor(x => x.ExamName)
                .NotEmpty().WithMessage("اسم الامتحان مطلوب")
                .MaximumLength(200).WithMessage("اسم الامتحان يجب ألا يتجاوز 200 حرف");

            RuleFor(x => x.ExamTypeId)
                .GreaterThan(0).WithMessage("نوع الامتحان مطلوب");

            RuleFor(x => x.SubjectId)
                .GreaterThan(0).WithMessage("المادة مطلوبة");

            RuleFor(x => x.GradeId)
                .GreaterThan(0).WithMessage("الصف الدراسي مطلوب");

            RuleFor(x => x.Term)
                .InclusiveBetween(1, 2).WithMessage("الفصل الدراسي يجب أن يكون 1 أو 2");

            RuleFor(x => x.MaxGrade)
                .GreaterThan(0).WithMessage("النهاية العظمى يجب أن تكون أكبر من صفر");

            RuleFor(x => x.MinGrade)
                .GreaterThan(0).WithMessage("النهاية الصغرى يجب أن تكون أكبر من صفر")
                .LessThan(x => x.MaxGrade).WithMessage("النهاية الصغرى يجب أن تكون أقل من النهاية العظمى");
        }
    }

    public class BulkGradeEntryValidator : AbstractValidator<BulkGradeEntryCommand>
    {
        public BulkGradeEntryValidator()
        {
            RuleFor(x => x.ExamId)
                .GreaterThan(0).WithMessage("الامتحان مطلوب");

            RuleFor(x => x.SectionId)
                .GreaterThan(0).WithMessage("الشعبة مطلوبة");

            RuleFor(x => x.SubjectId)
                .GreaterThan(0).WithMessage("المادة مطلوبة");

            RuleFor(x => x.Grades)
                .NotNull().WithMessage("قائمة الدرجات مطلوبة")
                .NotEmpty().WithMessage("يجب إدخال درجة واحدة على الأقل");

            RuleForEach(x => x.Grades).ChildRules(grade =>
            {
                grade.RuleFor(g => g.StudentId)
                    .GreaterThan(0).WithMessage("معرف الطالب غير صحيح");

                grade.RuleFor(g => g.MarksObtained)
                    .GreaterThanOrEqualTo(0).WithMessage("الدرجة لا يمكن أن تكون سالبة");
            });
        }
    }
}
