using MediatR;
using Smart_School_Managment_System.Application.DTOs.Exams;

namespace Smart_School_Managment_System.Application.Commands.Exams
{
    /// <summary>
    /// أمر إنشاء نوع امتحان جديد
    /// </summary>
    public class CreateExamTypeCommand : IRequest<ExamTypeDto>
    {
        public string TypeName { get; set; }
        public string TypeNameAr { get; set; }
        public int WeightPercentage { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
    }

    /// <summary>
    /// أمر إعداد امتحان جديد (ExamSetup)
    /// </summary>
    public class CreateExamSetupCommand : IRequest<ExamSetupDto>
    {
        public string ExamName { get; set; }
        public long ExamTypeId { get; set; }
        public long SubjectId { get; set; }
        public long GradeId { get; set; }
        public long AcademicYearId { get; set; }
        public int Term { get; set; }
        public decimal MaxGrade { get; set; }
        public decimal MinGrade { get; set; }
        public int DurationMinutes { get; set; }
        public System.DateTime? ExamDate { get; set; }
        public string Instructions { get; set; }
    }

    /// <summary>
    /// أمر رصد الدرجات بشكل جماعي
    /// </summary>
    public class BulkGradeEntryCommand : IRequest<bool>
    {
        public long ExamId { get; set; }
        public long SectionId { get; set; }
        public long SubjectId { get; set; }
        public System.Collections.Generic.List<GradeEntryItemDto> Grades { get; set; }
    }

    /// <summary>
    /// أمر تحديث الدرجات بشكل جماعي
    /// </summary>
    public class UpdateBulkGradesCommand : IRequest<bool>
    {
        public System.Collections.Generic.List<UpdateGradeItemDto> Grades { get; set; }
    }
}
