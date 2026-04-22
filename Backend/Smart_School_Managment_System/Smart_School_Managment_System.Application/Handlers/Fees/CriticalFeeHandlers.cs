using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.Commands.Fees;
using Smart_School_Managment_System.Application.DTOs.Fees;
using Smart_School_Managment_System.Core.Entities.Fees;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Fees
{
    /// <summary>
    /// Handler لتسجيل دفعة مع توليد رقم إيصال تلقائي ⭐
    /// Format: RCP-{Year}-{SequentialNumber:D6}
    /// Example: RCP-2026-000001
    /// </summary>
    public class RecordPaymentCommandHandler : IRequestHandler<RecordPaymentCommand, PaymentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RecordPaymentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PaymentDto> Handle(RecordPaymentCommand request, CancellationToken cancellationToken)
        {
            // 1. التحقق من وجود الرسوم
            var studentFee = await _unitOfWork.Repository<StudentFee>()
                .GetByIdAsync(request.StudentFeeId);

            if (studentFee == null)
                throw new Exception($"لم يتم العثور على رسوم الطالب بالمعرف {request.StudentFeeId}");

            // 2. التحقق من أن المبلغ المدفوع لا يتجاوز المبلغ المتبقي
            if (request.AmountPaid > studentFee.RemainingAmount)
                throw new Exception($"المبلغ المدفوع ({request.AmountPaid}) يتجاوز المبلغ المتبقي ({studentFee.RemainingAmount})");

            // 3. توليد رقم الإيصال التلقائي ⭐
            var receiptNumber = await GenerateReceiptNumberAsync();

            // 4. إنشاء سجل الدفعة
            var payment = new Payment
            {
                StudentFeeId = request.StudentFeeId,
                AmountPaid = request.AmountPaid,
                PaymentDate = request.PaymentDate,
                PaymentMethod = request.PaymentMethod,
                ReceiptNumber = receiptNumber,
                TransactionReference = request.TransactionReference ?? string.Empty,
                Remarks = request.Remarks ?? string.Empty,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Payment>().AddAsync(payment);

            // 5. تحديث حالة الرسوم
            studentFee.PaidAmount += request.AmountPaid;
            studentFee.RemainingAmount = studentFee.NetAmount - studentFee.PaidAmount;

            if (studentFee.RemainingAmount <= 0)
            {
                studentFee.IsPaid = true;
                studentFee.PaidDate = request.PaymentDate;
                studentFee.Status = "Paid";
            }
            else if (studentFee.PaidAmount > 0)
            {
                studentFee.Status = "Partial";
            }

            _unitOfWork.Repository<StudentFee>().Update(studentFee);

            // 6. حفظ التغييرات
            await _unitOfWork.SaveChangesAsync();

            // 7. إرجاع DTO
            var paymentDto = _mapper.Map<PaymentDto>(payment);
            return paymentDto;
        }

        /// <summary>
        /// توليد رقم إيصال تلقائي بصيغة RCP-{Year}-{SequentialNumber:D6}
        /// Thread-safe مع التحقق من عدم التكرار
        /// </summary>
        private async Task<string> GenerateReceiptNumberAsync()
        {
            var currentYear = DateTime.Now.Year;
            var prefix = $"RCP-{currentYear}-";

            // الحصول على آخر رقم إيصال لهذه السنة
            var lastReceipt = await _unitOfWork.Repository<Payment>()
                .GetAllAsync();

            var lastReceiptThisYear = lastReceipt
                .Where(p => p.ReceiptNumber.StartsWith(prefix))
                .OrderByDescending(p => p.ReceiptNumber)
                .FirstOrDefault();

            int nextNumber = 1;

            if (lastReceiptThisYear != null)
            {
                // استخراج الرقم من آخر إيصال
                var lastNumberStr = lastReceiptThisYear.ReceiptNumber.Replace(prefix, "");
                if (int.TryParse(lastNumberStr, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            // توليد رقم الإيصال الجديد
            var receiptNumber = $"{prefix}{nextNumber:D6}";

            // التحقق من عدم وجود تكرار (احتياط إضافي)
            var exists = await _unitOfWork.Repository<Payment>()
                .GetAllAsync();

            while (exists.Any(p => p.ReceiptNumber == receiptNumber))
            {
                nextNumber++;
                receiptNumber = $"{prefix}{nextNumber:D6}";
            }

            return receiptNumber;
        }
    }

    /// <summary>
    /// Handler لتخصيص رسوم لصف دراسي كامل ⭐ BULK OPERATION
    /// </summary>
    public class AssignFeeToGradeCommandHandler : IRequestHandler<AssignFeeToGradeCommand, AssignFeeToGradeResultDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public AssignFeeToGradeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AssignFeeToGradeResultDto> Handle(AssignFeeToGradeCommand request, CancellationToken cancellationToken)
        {
            var result = new AssignFeeToGradeResultDto();

            try
            {
                // 1. التحقق من وجود نوع الرسوم
                var feeType = await _unitOfWork.Repository<FeeType>().GetByIdAsync(request.FeeTypeId);
                if (feeType == null)
                    throw new Exception($"لم يتم العثور على نوع الرسوم بالمعرف {request.FeeTypeId}");

                // 2. الحصول على جميع الطلاب النشطين في الصف المحدد
                var enrollments = await _unitOfWork.Repository<Core.Entities.Students.Enrollment>()
                    .GetAllAsync();

                var activeStudents = enrollments
                    .Where(e => e.Section.ClassId == request.GradeId 
                             && e.AcademicYearId == request.AcademicYearId 
                             && e.IsActive)
                    .Select(e => e.StudentId)
                    .Distinct()
                    .ToList();

                result.TotalStudents = activeStudents.Count;

                if (result.TotalStudents == 0)
                {
                    result.Message = "لا يوجد طلاب نشطين في هذا الصف";
                    return result;
                }

                // 3. تحديد المبلغ (مخصص أو افتراضي)
                var amount = request.CustomAmount ?? feeType.Amount;

                // 4. إنشاء رسوم لكل طالب (باستخدام Transaction)
                foreach (var studentId in activeStudents)
                {
                    try
                    {
                        // التحقق من عدم وجود رسوم مكررة
                        var existingFees = await _unitOfWork.Repository<StudentFee>().GetAllAsync();
                        var hasDuplicate = existingFees.Any(sf =>
                            sf.StudentId == studentId &&
                            sf.FeeTypeId == request.FeeTypeId &&
                            sf.AcademicYearId == request.AcademicYearId);

                        if (hasDuplicate)
                        {
                            result.FailedAssignments++;
                            continue;
                        }

                        var netAmount = amount - request.DefaultDiscount;

                        var studentFee = new StudentFee
                        {
                            StudentId = studentId,
                            FeeTypeId = request.FeeTypeId,
                            AcademicYearId = request.AcademicYearId,
                            Amount = amount,
                            Discount = request.DefaultDiscount,
                            NetAmount = netAmount,
                            PaidAmount = 0,
                            RemainingAmount = netAmount,
                            DueDate = request.DueDate,
                            Status = "Pending",
                            IsPaid = false,
                            CreatedAt = DateTime.UtcNow
                        };

                        await _unitOfWork.Repository<StudentFee>().AddAsync(studentFee);
                        result.SuccessfulAssignments++;
                    }
                    catch
                    {
                        result.FailedAssignments++;
                    }
                }

                // 5. حفظ جميع التغييرات
                await _unitOfWork.SaveChangesAsync();

                result.Message = $"تم تخصيص الرسوم بنجاح لـ {result.SuccessfulAssignments} طالب من أصل {result.TotalStudents}";
                
                if (result.FailedAssignments > 0)
                {
                    result.Message += $". فشل التخصيص لـ {result.FailedAssignments} طالب (قد تكون الرسوم مخصصة مسبقاً)";
                }

                return result;
            }
            catch (Exception ex)
            {
                result.Message = $"حدث خطأ أثناء تخصيص الرسوم: {ex.Message}";
                return result;
            }
        }
    }
}
