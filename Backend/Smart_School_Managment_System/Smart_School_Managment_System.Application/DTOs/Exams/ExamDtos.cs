using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.DTOs.Exams
{
    // ==========================================
    // ExamType DTOs
    // ==========================================

    public class ExamTypeDto
    {
        public long Id { get; set; }
        public string TypeName { get; set; }
        public string TypeNameAr { get; set; }
        public int WeightPercentage { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class CreateExamTypeDto
    {
        public string TypeName { get; set; }
        public string TypeNameAr { get; set; }
        public int WeightPercentage { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
    }

    // ==========================================
    // Exam Setup DTOs
    // ==========================================

    public class ExamSetupDto
    {
        public long Id { get; set; }
        public string ExamName { get; set; }
        public long ExamTypeId { get; set; }
        public string ExamTypeName { get; set; }
        public long SubjectId { get; set; }
        public string SubjectName { get; set; }
        public long GradeId { get; set; }
        public string GradeName { get; set; }
        public long AcademicYearId { get; set; }
        public string AcademicYearName { get; set; }
        public int Term { get; set; }
        public decimal MaxGrade { get; set; }
        public decimal MinGrade { get; set; }
        public int DurationMinutes { get; set; }
        public DateTime? ExamDate { get; set; }
        public string Instructions { get; set; }
    }

    public class CreateExamSetupDto
    {
        public string ExamName { get; set; }
        public long ExamTypeId { get; set; }
        public long SubjectId { get; set; }
        public long GradeId { get; set; }
        public long AcademicYearId { get; set; }
        public int Term { get; set; } // 1 or 2
        public decimal MaxGrade { get; set; }
        public decimal MinGrade { get; set; }
        public int DurationMinutes { get; set; }
        public DateTime? ExamDate { get; set; }
        public string Instructions { get; set; }
    }

    // ==========================================
    // Student Grade DTOs
    // ==========================================

    public class StudentGradeDto
    {
        public long Id { get; set; }
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public long SubjectId { get; set; }
        public string SubjectName { get; set; }
        public decimal MarksObtained { get; set; }
        public string Grade { get; set; }
        public string Remarks { get; set; }
        public bool IsPassed { get; set; }
        public long? TeacherId { get; set; }
        public string TeacherName { get; set; }
    }

    public class GradeEntryItemDto
    {
        public long StudentId { get; set; }
        public decimal MarksObtained { get; set; }
        public string Remarks { get; set; }
    }

    public class BulkGradeEntryDto
    {
        public long ExamId { get; set; }
        public long SectionId { get; set; }
        public long SubjectId { get; set; }
        public List<GradeEntryItemDto> Grades { get; set; }
    }

    public class UpdateBulkGradesDto
    {
        public List<UpdateGradeItemDto> Grades { get; set; }
    }

    public class UpdateGradeItemDto
    {
        public long ExamResultId { get; set; }
        public decimal MarksObtained { get; set; }
        public string Remarks { get; set; }
    }

    // ==========================================
    // Reports DTOs
    // ==========================================

    public class StudentReportDto
    {
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public string GradeName { get; set; }
        public string SectionName { get; set; }
        public string AcademicYear { get; set; }
        public List<SubjectGradeDto> Subjects { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal ObtainedMarks { get; set; }
        public double Percentage { get; set; }
        public string OverallGrade { get; set; }
        public int Rank { get; set; } // ترتيب الطالب
    }

    public class SubjectGradeDto
    {
        public string SubjectName { get; set; }
        public decimal MaxGrade { get; set; }
        public decimal MarksObtained { get; set; }
        public string Grade { get; set; }
        public bool IsPassed { get; set; }
    }

    public class ClassStatisticsDto
    {
        public long ExamId { get; set; }
        public string ExamName { get; set; }
        public int TotalStudents { get; set; }
        public int PassedStudents { get; set; }
        public int FailedStudents { get; set; }
        public double PassPercentage { get; set; }
        public decimal HighestMark { get; set; }
        public decimal LowestMark { get; set; }
        public decimal AverageMark { get; set; }
        public List<SubjectStatisticsDto> SubjectStats { get; set; }
    }

    public class SubjectStatisticsDto
    {
        public string SubjectName { get; set; }
        public decimal AverageMark { get; set; }
        public decimal HighestMark { get; set; }
        public decimal LowestMark { get; set; }
        public double PassPercentage { get; set; }
    }

    public class TopStudentDto
    {
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public string AdmissionNumber { get; set; }
        public decimal TotalMarks { get; set; }
        public double Percentage { get; set; }
        public int Rank { get; set; }
    }
}
