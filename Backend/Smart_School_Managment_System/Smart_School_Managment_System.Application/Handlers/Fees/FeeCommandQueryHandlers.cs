using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.Commands.Fees;
using Smart_School_Managment_System.Application.DTOs.Fees;
using Smart_School_Managment_System.Application.Queries.Fees;
using Smart_School_Managment_System.Core.Common;
using Smart_School_Managment_System.Core.Entities.Fees;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.Fees
{
    /// <summary>
    /// Handler لإنشاء نوع رسوم جديد
    /// </summary>
    public class CreateFeeTypeCommandHandler : IRequestHandler<CreateFeeTypeCommand, FeeTypeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateFeeTypeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<FeeTypeDto> Handle(CreateFeeTypeCommand request, CancellationToken cancellationToken)
        {
            // التحقق من عدم تكرار الاسم
            var existingFeeTypes = await _unitOfWork.Repository<FeeType>().GetAllAsync();
            if (existingFeeTypes.Any(ft => ft.FeeTypeName == request.FeeTypeName))
                throw new Exception($"نوع الرسوم {request.FeeTypeName} موجود بالفعل");

            var feeType = new FeeType
            {
                FeeTypeName = request.FeeTypeName,
                Description = request.Description,
                Amount = request.Amount,
                Frequency = request.Frequency,
                IsMandatory = request.IsMandatory,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<FeeType>().AddAsync(feeType);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<FeeTypeDto>(feeType);
        }
    }

    /// <summary>
    /// Handler لتخصيص رسوم لطالب واحد
    /// </summary>
    public class AssignFeeToStudentCommandHandler : IRequestHandler<AssignFeeToStudentCommand, StudentFeeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AssignFeeToStudentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<StudentFeeDto> Handle(AssignFeeToStudentCommand request, CancellationToken cancellationToken)
        {
            // التحقق من وجود الطالب
            var student = await _unitOfWork.Repository<Core.Entities.Students.Student>().GetByIdAsync(request.StudentId);
            if (student == null)
                throw new Exception($"لم يتم العثور على الطالب بالمعرف {request.StudentId}");

            // التحقق من وجود نوع الرسوم
            var feeType = await _unitOfWork.Repository<FeeType>().GetByIdAsync(request.FeeTypeId);
            if (feeType == null)
                throw new Exception($"لم يتم العثور على نوع الرسوم بالمعرف {request.FeeTypeId}");

            // التحقق من عدم التكرار
            var existingFees = await _unitOfWork.Repository<StudentFee>().GetAllAsync();
            if (existingFees.Any(sf => sf.StudentId == request.StudentId && 
                                      sf.FeeTypeId == request.FeeTypeId && 
                                      sf.AcademicYearId == request.AcademicYearId))
                throw new Exception("الرسوم مخصصة للطالب بالفعل في هذه السنة الدراسية");

            var amount = request.CustomAmount ?? feeType.Amount;
            var netAmount = amount - request.Discount;

            var studentFee = new StudentFee
            {
                StudentId = request.StudentId,
                FeeTypeId = request.FeeTypeId,
                AcademicYearId = request.AcademicYearId,
                Amount = amount,
                Discount = request.Discount,
                NetAmount = netAmount,
                PaidAmount = 0,
                RemainingAmount = netAmount,
                DueDate = request.DueDate,
                Status = "Pending",
                IsPaid = false,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<StudentFee>().AddAsync(studentFee);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<StudentFeeDto>(studentFee);
        }
    }

    /// <summary>
    /// Handler لتطبيق خصم على رسوم الطالب
    /// </summary>
    public class ApplyDiscountCommandHandler : IRequestHandler<ApplyDiscountCommand, StudentFeeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ApplyDiscountCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<StudentFeeDto> Handle(ApplyDiscountCommand request, CancellationToken cancellationToken)
        {
            var studentFee = await _unitOfWork.Repository<StudentFee>().GetByIdAsync(request.StudentFeeId);
            if (studentFee == null)
                throw new Exception($"لم يتم العثور على رسوم الطالب بالمعرف {request.StudentFeeId}");

            if (studentFee.IsPaid)
                throw new Exception("لا يمكن تطبيق خصم على رسوم مدفوعة بالكامل");

            // التحقق من أن الخصم لا يتجاوز المبلغ الأصلي
            if (request.DiscountAmount > studentFee.Amount)
                throw new Exception("الخصم لا يمكن أن يتجاوز المبلغ الأصلي");

            studentFee.Discount = request.DiscountAmount;
            studentFee.NetAmount = studentFee.Amount - studentFee.Discount;
            studentFee.RemainingAmount = studentFee.NetAmount - studentFee.PaidAmount;
            studentFee.UpdatedAt = DateTime.UtcNow;

            // تحديث الحالة إذا أصبح المبلغ المتبقي صفر
            if (studentFee.RemainingAmount <= 0)
            {
                studentFee.IsPaid = true;
                studentFee.PaidDate = DateTime.UtcNow;
                studentFee.Status = "Paid";
            }

            _unitOfWork.Repository<StudentFee>().Update(studentFee);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<StudentFeeDto>(studentFee);
        }
    }

    /// <summary>
    /// Handler للحصول على جميع أنواع الرسوم
    /// </summary>
    public class GetAllFeeTypesQueryHandler : IRequestHandler<GetAllFeeTypesQuery, PaginatedResult<FeeTypeDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllFeeTypesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PaginatedResult<FeeTypeDto>> Handle(GetAllFeeTypesQuery request, CancellationToken cancellationToken)
        {
            var allFeeTypes = await _unitOfWork.Repository<FeeType>().GetAllAsync();

            var query = allFeeTypes.AsQueryable();

            if (request.IsActive.HasValue)
            {
                query = query.Where(ft => ft.IsActive == request.IsActive.Value);
            }

            var totalCount = query.Count();

            var feeTypes = query
                .OrderBy(ft => ft.FeeTypeName)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var feeTypeDtos = _mapper.Map<List<FeeTypeDto>>(feeTypes);

            return new PaginatedResult<FeeTypeDto>
            {
                Items = feeTypeDtos,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }

    /// <summary>
    /// Handler للحصول على رسوم طالب معين
    /// </summary>
    public class GetStudentFeesQueryHandler : IRequestHandler<GetStudentFeesQuery, List<StudentFeeDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetStudentFeesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<StudentFeeDto>> Handle(GetStudentFeesQuery request, CancellationToken cancellationToken)
        {
            var allFees = await _unitOfWork.Repository<StudentFee>().GetAllAsync();

            var query = allFees.Where(sf => sf.StudentId == request.StudentId);

            if (request.AcademicYearId.HasValue)
            {
                query = query.Where(sf => sf.AcademicYearId == request.AcademicYearId.Value);
            }

            if (request.IsPaid.HasValue)
            {
                query = query.Where(sf => sf.IsPaid == request.IsPaid.Value);
            }

            var fees = query.OrderByDescending(sf => sf.CreatedAt).ToList();

            return _mapper.Map<List<StudentFeeDto>>(fees);
        }
    }

    /// <summary>
    /// Handler للحصول على سجل الدفعات
    /// </summary>
    public class GetPaymentHistoryQueryHandler : IRequestHandler<GetPaymentHistoryQuery, PaginatedResult<PaymentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetPaymentHistoryQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PaginatedResult<PaymentDto>> Handle(GetPaymentHistoryQuery request, CancellationToken cancellationToken)
        {
            var allPayments = await _unitOfWork.Repository<Payment>().GetAllAsync();

            var query = allPayments.AsQueryable();

            if (request.StudentId.HasValue)
            {
                query = query.Where(p => p.StudentFee.StudentId == request.StudentId.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(p => p.PaymentDate >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(p => p.PaymentDate <= request.ToDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.PaymentMethod))
            {
                query = query.Where(p => p.PaymentMethod == request.PaymentMethod);
            }

            var totalCount = query.Count();

            var payments = query
                .OrderByDescending(p => p.PaymentDate)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var paymentDtos = _mapper.Map<List<PaymentDto>>(payments);

            return new PaginatedResult<PaymentDto>
            {
                Items = paymentDtos,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }

    /// <summary>
    /// Handler للحصول على دفعة بالمعرف
    /// </summary>
    public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, PaymentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetPaymentByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PaymentDto> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
        {
            var payment = await _unitOfWork.Repository<Payment>().GetByIdAsync(request.Id);
            if (payment == null)
                return null;

            return _mapper.Map<PaymentDto>(payment);
        }
    }

    /// <summary>
    /// Handler للحصول على إحصائيات تحصيل الرسوم
    /// </summary>
    public class GetFeeCollectionStatsQueryHandler : IRequestHandler<GetFeeCollectionStatsQuery, FeeCollectionStatsDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetFeeCollectionStatsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FeeCollectionStatsDto> Handle(GetFeeCollectionStatsQuery request, CancellationToken cancellationToken)
        {
            var allFees = await _unitOfWork.Repository<StudentFee>().GetAllAsync();
            var fees = allFees.Where(sf => sf.AcademicYearId == request.AcademicYearId).ToList();

            if (!fees.Any())
            {
                return new FeeCollectionStatsDto
                {
                    AcademicYearId = request.AcademicYearId,
                    AcademicYearName = "غير محدد",
                    ByFeeType = new List<FeeTypeCollectionStat>()
                };
            }

            var totalFeesAssigned = fees.Sum(f => f.Amount);
            var totalDiscounts = fees.Sum(f => f.Discount);
            var totalCollected = fees.Sum(f => f.PaidAmount);
            var totalOutstanding = fees.Sum(f => f.RemainingAmount);

            var studentIds = fees.Select(f => f.StudentId).Distinct().ToList();
            var studentsFullyPaid = fees.GroupBy(f => f.StudentId)
                .Count(g => g.All(f => f.IsPaid));

            // إحصائيات حسب نوع الرسوم
            var byFeeType = fees.GroupBy(f => f.FeeType?.FeeTypeName ?? "غير محدد")
                .Select(g => new FeeTypeCollectionStat
                {
                    FeeTypeName = g.Key,
                    TotalAssigned = g.Sum(f => f.Amount),
                    TotalCollected = g.Sum(f => f.PaidAmount),
                    Outstanding = g.Sum(f => f.RemainingAmount),
                    CollectionPercentage = g.Sum(f => f.Amount) > 0 
                        ? (g.Sum(f => f.PaidAmount) / g.Sum(f => f.Amount)) * 100 
                        : 0
                })
                .ToList();

            return new FeeCollectionStatsDto
            {
                AcademicYearId = request.AcademicYearId,
                AcademicYearName = fees.FirstOrDefault()?.AcademicYear?.YearName ?? "غير محدد",
                TotalFeesAssigned = totalFeesAssigned,
                TotalDiscounts = totalDiscounts,
                TotalCollected = totalCollected,
                TotalOutstanding = totalOutstanding,
                CollectionPercentage = totalFeesAssigned > 0 ? (totalCollected / totalFeesAssigned) * 100 : 0,
                TotalStudents = studentIds.Count,
                StudentsFullyPaid = studentsFullyPaid,
                StudentsWithOutstanding = studentIds.Count - studentsFullyPaid,
                ByFeeType = byFeeType
            };
        }
    }
}
