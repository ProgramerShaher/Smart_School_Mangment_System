using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.DTOs.Fees
{
    /// <summary>
    /// DTO لعرض نوع الرسوم
    /// </summary>
    public class FeeTypeDto
    {
        public long Id { get; set; }
        public string FeeTypeName { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Frequency { get; set; }
        public bool IsMandatory { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// DTO لإنشاء نوع رسوم جديد
    /// </summary>
    public class CreateFeeTypeDto
    {
        public string FeeTypeName { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Frequency { get; set; } // Monthly, Quarterly, Yearly, OneTime
        public bool IsMandatory { get; set; }
    }

    /// <summary>
    /// DTO لتحديث نوع الرسوم
    /// </summary>
    public class UpdateFeeTypeDto
    {
        public long Id { get; set; }
        public string FeeTypeName { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Frequency { get; set; }
        public bool IsMandatory { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// DTO لعرض رسوم الطالب
    /// </summary>
    public class StudentFeeDto
    {
        public long Id { get; set; }
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public long FeeTypeId { get; set; }
        public string FeeTypeName { get; set; }
        public long AcademicYearId { get; set; }
        public string AcademicYearName { get; set; }
        public decimal Amount { get; set; }
        public decimal Discount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }
    }

    /// <summary>
    /// DTO لتخصيص رسوم لطالب واحد
    /// </summary>
    public class AssignFeeToStudentDto
    {
        public long StudentId { get; set; }
        public long FeeTypeId { get; set; }
        public long AcademicYearId { get; set; }
        public decimal? CustomAmount { get; set; } // اختياري - إذا كان مختلف عن المبلغ الافتراضي
        public decimal Discount { get; set; }
        public DateTime DueDate { get; set; }
    }

    /// <summary>
    /// DTO لتخصيص رسوم لصف دراسي كامل ⭐ BULK OPERATION
    /// </summary>
    public class AssignFeeToGradeDto
    {
        public long GradeId { get; set; }
        public long FeeTypeId { get; set; }
        public long AcademicYearId { get; set; }
        public decimal? CustomAmount { get; set; }
        public decimal DefaultDiscount { get; set; }
        public DateTime DueDate { get; set; }
    }

    /// <summary>
    /// DTO لتحديث حالة الرسوم أو تطبيق خصم
    /// </summary>
    public class UpdateStudentFeeDto
    {
        public long Id { get; set; }
        public decimal? Discount { get; set; }
        public DateTime? DueDate { get; set; }
        public string Status { get; set; }
    }

    /// <summary>
    /// DTO لتسجيل دفعة
    /// </summary>
    public class RecordPaymentDto
    {
        public long StudentFeeId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } // Cash, Card, BankTransfer, Cheque
        public string TransactionReference { get; set; }
        public string Remarks { get; set; }
    }

    /// <summary>
    /// DTO لعرض تفاصيل الدفعة
    /// </summary>
    public class PaymentDto
    {
        public long Id { get; set; }
        public long StudentFeeId { get; set; }
        public string StudentName { get; set; }
        public string FeeTypeName { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public string ReceiptNumber { get; set; } // ⭐ Auto-generated
        public string TransactionReference { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// DTO لإيصال الدفع
    /// </summary>
    public class ReceiptDto
    {
        public string ReceiptNumber { get; set; }
        public DateTime PaymentDate { get; set; }
        public string StudentName { get; set; }
        public string ParentName { get; set; }
        public string FeeTypeName { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; }
        public string TransactionReference { get; set; }
        public string Remarks { get; set; }
        public string IssuedBy { get; set; }
    }

    /// <summary>
    /// DTO لتقرير الرسوم المتأخرة
    /// </summary>
    public class OutstandingFeesReportDto
    {
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public string ClassName { get; set; }
        public string ParentName { get; set; }
        public string ParentPhone { get; set; }
        public List<OutstandingFeeItem> OutstandingFees { get; set; }
        public decimal TotalOutstanding { get; set; }
    }

    /// <summary>
    /// عنصر رسوم متأخرة
    /// </summary>
    public class OutstandingFeeItem
    {
        public long FeeId { get; set; }
        public string FeeTypeName { get; set; }
        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public DateTime DueDate { get; set; }
        public int DaysOverdue { get; set; }
    }

    /// <summary>
    /// DTO لإحصائيات تحصيل الرسوم
    /// </summary>
    public class FeeCollectionStatsDto
    {
        public long AcademicYearId { get; set; }
        public string AcademicYearName { get; set; }
        public decimal TotalFeesAssigned { get; set; }
        public decimal TotalDiscounts { get; set; }
        public decimal TotalCollected { get; set; }
        public decimal TotalOutstanding { get; set; }
        public decimal CollectionPercentage { get; set; }
        public int TotalStudents { get; set; }
        public int StudentsFullyPaid { get; set; }
        public int StudentsWithOutstanding { get; set; }
        public List<FeeTypeCollectionStat> ByFeeType { get; set; }
    }

    /// <summary>
    /// إحصائيات حسب نوع الرسوم
    /// </summary>
    public class FeeTypeCollectionStat
    {
        public string FeeTypeName { get; set; }
        public decimal TotalAssigned { get; set; }
        public decimal TotalCollected { get; set; }
        public decimal Outstanding { get; set; }
        public decimal CollectionPercentage { get; set; }
    }

    /// <summary>
    /// DTO للملخص المالي لولي الأمر ⭐ مع حسابات دقيقة
    /// </summary>
    public class ParentFinancialSummaryDto
    {
        public long ParentId { get; set; }
        public string ParentName { get; set; }
        public List<StudentFinancialSummary> Students { get; set; }
        public decimal TotalFeesAllStudents { get; set; }
        public decimal TotalDiscountsAllStudents { get; set; }
        public decimal TotalPaidAllStudents { get; set; }
        public decimal TotalOutstandingAllStudents { get; set; } // ⭐ = Total - Discounts - Paid
    }

    /// <summary>
    /// ملخص مالي لطالب واحد
    /// </summary>
    public class StudentFinancialSummary
    {
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public string ClassName { get; set; }
        public decimal TotalFees { get; set; }
        public decimal TotalDiscounts { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal Outstanding { get; set; } // ⭐ = TotalFees - TotalDiscounts - TotalPaid
        public List<StudentFeeDto> Fees { get; set; }
    }

    /// <summary>
    /// DTO لعرض خطة الرسوم
    /// </summary>
    public class FeePlanDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long? AcademicYearId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// DTO لإنشاء خطة رسوم جديدة
    /// </summary>
    public class CreateFeePlanDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public long? AcademicYearId { get; set; }
        public decimal TotalAmount { get; set; }
    }

    /// <summary>
    /// DTO لتحديث خطة الرسوم
    /// </summary>
    public class UpdateFeePlanDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long? AcademicYearId { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
