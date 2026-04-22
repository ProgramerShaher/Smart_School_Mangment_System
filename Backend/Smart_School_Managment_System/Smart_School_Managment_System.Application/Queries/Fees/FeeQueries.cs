using MediatR;
using Smart_School_Managment_System.Application.DTOs.Fees;
using Smart_School_Managment_System.Core.Common;
using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Fees
{
    /// <summary>
    /// استعلام للحصول على جميع أنواع الرسوم
    /// </summary>
    public class GetAllFeeTypesQuery : IRequest<PaginatedResult<FeeTypeDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool? IsActive { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على رسوم طالب معين
    /// </summary>
    public class GetStudentFeesQuery : IRequest<List<StudentFeeDto>>
    {
        public long StudentId { get; set; }
        public long? AcademicYearId { get; set; }
        public bool? IsPaid { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على الرسوم المتأخرة
    /// </summary>
    public class GetOutstandingFeesQuery : IRequest<List<OutstandingFeesReportDto>>
    {
        public long? AcademicYearId { get; set; }
        public long? GradeId { get; set; }
        public int? MinDaysOverdue { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على سجل الدفعات
    /// </summary>
    public class GetPaymentHistoryQuery : IRequest<PaginatedResult<PaymentDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public long? StudentId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string PaymentMethod { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على دفعة بالمعرف
    /// </summary>
    public class GetPaymentByIdQuery : IRequest<PaymentDto>
    {
        public long Id { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على إحصائيات تحصيل الرسوم
    /// </summary>
    public class GetFeeCollectionStatsQuery : IRequest<FeeCollectionStatsDto>
    {
        public long AcademicYearId { get; set; }
    }

    /// <summary>
    /// استعلام للحصول على الملخص المالي لولي الأمر ⭐
    /// </summary>
    public class GetParentFinancialSummaryQuery : IRequest<ParentFinancialSummaryDto>
    {
        public long ParentId { get; set; }
        public long? AcademicYearId { get; set; }
    }
}
