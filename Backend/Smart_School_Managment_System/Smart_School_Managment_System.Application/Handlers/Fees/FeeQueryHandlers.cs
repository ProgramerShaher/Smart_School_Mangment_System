using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.DTOs.Fees;
using Smart_School_Managment_System.Application.Queries.Fees;
using Smart_School_Managment_System.Core.Entities.Fees;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Fees
{
    /// <summary>
    /// Handler للحصول على الملخص المالي لولي الأمر ⭐
    /// مع حسابات دقيقة: Outstanding = Total - Discounts - Paid
    /// </summary>
    public class GetParentFinancialSummaryQueryHandler : IRequestHandler<GetParentFinancialSummaryQuery, ParentFinancialSummaryDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetParentFinancialSummaryQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ParentFinancialSummaryDto> Handle(GetParentFinancialSummaryQuery request, CancellationToken cancellationToken)
        {
            // 1. الحصول على ولي الأمر
            var parent = await _unitOfWork.Repository<Parent>().GetByIdAsync(request.ParentId);
            if (parent == null)
                throw new System.Exception($"لم يتم العثور على ولي الأمر بالمعرف {request.ParentId}");

            // 2. الحصول على جميع أبناء ولي الأمر
            var studentParents = await _unitOfWork.Repository<StudentParent>().GetAllAsync();
            var studentIds = studentParents
                .Where(sp => sp.ParentId == request.ParentId)
                .Select(sp => sp.StudentId)
                .ToList();

            // 3. الحصول على رسوم جميع الأبناء
            var allStudentFees = await _unitOfWork.Repository<StudentFee>().GetAllAsync();
            
            var studentFees = allStudentFees
                .Where(sf => studentIds.Contains(sf.StudentId))
                .ToList();

            // تطبيق فلتر السنة الدراسية إذا كان محدداً
            if (request.AcademicYearId.HasValue)
            {
                studentFees = studentFees
                    .Where(sf => sf.AcademicYearId == request.AcademicYearId.Value)
                    .ToList();
            }

            // 4. تجميع البيانات حسب الطالب
            var studentSummaries = new List<StudentFinancialSummary>();

            foreach (var studentId in studentIds)
            {
                var student = await _unitOfWork.Repository<Student>().GetByIdAsync(studentId);
                if (student == null) continue;

                var fees = studentFees.Where(sf => sf.StudentId == studentId).ToList();
                
                if (!fees.Any()) continue;

                // ⭐ الحسابات الدقيقة
                var totalFees = fees.Sum(f => f.Amount);
                var totalDiscounts = fees.Sum(f => f.Discount);
                var totalPaid = fees.Sum(f => f.PaidAmount);
                var outstanding = totalFees - totalDiscounts - totalPaid;

                var studentSummary = new StudentFinancialSummary
                {
                    StudentId = studentId,
                    StudentName = student.FullName,
                    ClassName = student.Enrollments?.FirstOrDefault()?.Section?.Class?.ClassName ?? "غير محدد",
                    TotalFees = totalFees,
                    TotalDiscounts = totalDiscounts,
                    TotalPaid = totalPaid,
                    Outstanding = outstanding,
                    Fees = _mapper.Map<List<StudentFeeDto>>(fees)
                };

                studentSummaries.Add(studentSummary);
            }

            // 5. حساب الإجماليات لجميع الأبناء ⭐
            var summary = new ParentFinancialSummaryDto
            {
                ParentId = request.ParentId,
                ParentName = parent.FullName,
                Students = studentSummaries,
                TotalFeesAllStudents = studentSummaries.Sum(s => s.TotalFees),
                TotalDiscountsAllStudents = studentSummaries.Sum(s => s.TotalDiscounts),
                TotalPaidAllStudents = studentSummaries.Sum(s => s.TotalPaid),
                TotalOutstandingAllStudents = studentSummaries.Sum(s => s.Outstanding)
            };

            return summary;
        }
    }

    /// <summary>
    /// Handler للحصول على تقرير الرسوم المتأخرة
    /// </summary>
    public class GetOutstandingFeesQueryHandler : IRequestHandler<GetOutstandingFeesQuery, List<OutstandingFeesReportDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetOutstandingFeesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<OutstandingFeesReportDto>> Handle(GetOutstandingFeesQuery request, CancellationToken cancellationToken)
        {
            var allFees = await _unitOfWork.Repository<StudentFee>().GetAllAsync();
            
            // فلترة الرسوم المتأخرة
            var outstandingFees = allFees
                .Where(sf => !sf.IsPaid && sf.RemainingAmount > 0 && sf.DueDate < System.DateTime.Today)
                .ToList();

            // تطبيق الفلاتر
            if (request.AcademicYearId.HasValue)
                outstandingFees = outstandingFees.Where(sf => sf.AcademicYearId == request.AcademicYearId.Value).ToList();

            if (request.MinDaysOverdue.HasValue)
            {
                var cutoffDate = System.DateTime.Today.AddDays(-request.MinDaysOverdue.Value);
                outstandingFees = outstandingFees.Where(sf => sf.DueDate <= cutoffDate).ToList();
            }

            // تجميع حسب الطالب
            var groupedByStudent = outstandingFees.GroupBy(sf => sf.StudentId);

            var report = new List<OutstandingFeesReportDto>();

            foreach (var group in groupedByStudent)
            {
                var student = await _unitOfWork.Repository<Student>().GetByIdAsync(group.Key);
                if (student == null) continue;

                // الحصول على ولي الأمر
                var studentParents = await _unitOfWork.Repository<StudentParent>().GetAllAsync();
                var primaryParent = studentParents
                    .Where(sp => sp.StudentId == group.Key && sp.IsPrimaryContact)
                    .FirstOrDefault();

                Parent parent = null;
                if (primaryParent != null)
                    parent = await _unitOfWork.Repository<Parent>().GetByIdAsync(primaryParent.ParentId);

                var items = group.Select(sf => new OutstandingFeeItem
                {
                    FeeId = sf.Id,
                    FeeTypeName = sf.FeeType?.FeeTypeName ?? "غير محدد",
                    Amount = sf.Amount,
                    PaidAmount = sf.PaidAmount,
                    RemainingAmount = sf.RemainingAmount,
                    DueDate = sf.DueDate,
                    DaysOverdue = (System.DateTime.Today - sf.DueDate).Days
                }).ToList();

                report.Add(new OutstandingFeesReportDto
                {
                    StudentId = group.Key,
                    StudentName = student.FullName,
                    ClassName = student.Enrollments?.FirstOrDefault()?.Section?.Class?.ClassName ?? "غير محدد",
                    ParentName = parent?.FullName ?? "غير محدد",
                    ParentPhone = parent?.Phone ?? "غير محدد",
                    OutstandingFees = items,
                    TotalOutstanding = items.Sum(i => i.RemainingAmount)
                });
            }

            return report.OrderByDescending(r => r.TotalOutstanding).ToList();
        }
    }
}
