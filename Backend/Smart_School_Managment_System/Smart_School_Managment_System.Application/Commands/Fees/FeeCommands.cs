using MediatR;
using Smart_School_Managment_System.Application.DTOs.Fees;
using System;

namespace Smart_School_Managment_System.Application.Commands.Fees
{
    /// <summary>
    /// أمر إنشاء نوع رسوم جديد
    /// </summary>
    public class CreateFeeTypeCommand : IRequest<FeeTypeDto>
    {
        public string FeeTypeName { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Frequency { get; set; }
        public bool IsMandatory { get; set; }
    }

    /// <summary>
    /// أمر تخصيص رسوم لطالب واحد
    /// </summary>
    public class AssignFeeToStudentCommand : IRequest<StudentFeeDto>
    {
        public long StudentId { get; set; }
        public long FeeTypeId { get; set; }
        public long AcademicYearId { get; set; }
        public decimal? CustomAmount { get; set; }
        public decimal Discount { get; set; }
        public DateTime DueDate { get; set; }
    }

    /// <summary>
    /// أمر تخصيص رسوم لصف دراسي كامل ⭐ BULK OPERATION
    /// </summary>
    public class AssignFeeToGradeCommand : IRequest<AssignFeeToGradeResultDto>
    {
        public long GradeId { get; set; }
        public long FeeTypeId { get; set; }
        public long AcademicYearId { get; set; }
        public decimal? CustomAmount { get; set; }
        public decimal DefaultDiscount { get; set; }
        public DateTime DueDate { get; set; }
    }

    /// <summary>
    /// نتيجة عملية التخصيص الجماعي
    /// </summary>
    public class AssignFeeToGradeResultDto
    {
        public int TotalStudents { get; set; }
        public int SuccessfulAssignments { get; set; }
        public int FailedAssignments { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// أمر تسجيل دفعة ⭐ مع توليد رقم إيصال تلقائي
    /// </summary>
    public class RecordPaymentCommand : IRequest<PaymentDto>
    {
        public long StudentFeeId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public string TransactionReference { get; set; }
        public string Remarks { get; set; }
    }

    /// <summary>
    /// أمر تطبيق خصم على رسوم الطالب
    /// </summary>
    public class ApplyDiscountCommand : IRequest<StudentFeeDto>
    {
        public long StudentFeeId { get; set; }
        public decimal DiscountAmount { get; set; }
        public string Reason { get; set; }
    }
}
