using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.Commands.HR;
using Smart_School_Managment_System.Application.DTOs.HR;
using Smart_School_Managment_System.Core.Entities.HR;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.HR
{
    /// <summary>
    /// Handler لتوليد كشف راتب تلقائي ⭐
    /// يحسب الراتب بناءً على الراتب الأساسي + البدلات - الاستقطاعات
    /// </summary>
    public class GeneratePayrollCommandHandler : IRequestHandler<GeneratePayrollCommand, PayrollDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GeneratePayrollCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PayrollDto> Handle(GeneratePayrollCommand request, CancellationToken cancellationToken)
        {
            // 1. التحقق من وجود الموظف
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);
            if (employee == null)
                throw new Exception($"لم يتم العثور على الموظف بالمعرف {request.EmployeeId}");

            // 2. التحقق من عدم وجود كشف راتب لنفس الشهر
            var existingPayrolls = await _unitOfWork.Repository<Payroll>().GetAllAsync();
            if (existingPayrolls.Any(p => p.EmployeeId == request.EmployeeId && 
                                         p.Month == request.Month && 
                                         p.Year == request.Year))
                throw new Exception($"كشف الراتب لشهر {request.Month}/{request.Year} موجود بالفعل");

            // 3. الحصول على الراتب الحالي للموظف
            var salaries = await _unitOfWork.Repository<Salary>().GetAllAsync();
            var currentSalary = salaries
                .Where(s => s.EmployeeId == request.EmployeeId && 
                           s.EffectiveFrom <= DateTime.Now &&
                           (s.EffectiveTo == null || s.EffectiveTo >= DateTime.Now))
                .OrderByDescending(s => s.EffectiveFrom)
                .FirstOrDefault();

            if (currentSalary == null)
                throw new Exception("لم يتم تحديد راتب للموظف");

            // 4. ⭐ حساب الراتب التلقائي
            decimal grossSalary = currentSalary.BasicSalary + currentSalary.Allowances;
            
            // إضافة المكافآت إن وجدت
            if (request.BonusAmount.HasValue && request.BonusAmount.Value > 0)
                grossSalary += request.BonusAmount.Value;

            // حساب الاستقطاعات
            decimal totalDeductions = currentSalary.Deductions;
            if (request.ExtraDeductions.HasValue && request.ExtraDeductions.Value > 0)
                totalDeductions += request.ExtraDeductions.Value;

            // الراتب الصافي
            decimal netSalary = grossSalary - totalDeductions;

            // 5. إنشاء كشف الراتب
            var payroll = new Payroll
            {
                EmployeeId = request.EmployeeId,
                Month = request.Month,
                Year = request.Year,
                GrossSalary = grossSalary,
                Deductions = totalDeductions,
                NetSalary = netSalary,
                PaymentDate = new DateTime(request.Year, request.Month, 
                    DateTime.DaysInMonth(request.Year, request.Month)),
                Status = "Pending",
                PaymentMethod = request.PaymentMethod ?? "BankTransfer",
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Payroll>().AddAsync(payroll);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PayrollDto>(payroll);
        }
    }

    /// <summary>
    /// Handler لطلب إجازة مع التحقق من الرصيد ⭐
    /// </summary>
    public class CreateLeaveRequestCommandHandler : IRequestHandler<CreateLeaveRequestCommand, LeaveDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateLeaveRequestCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<LeaveDto> Handle(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            // 1. التحقق من وجود الموظف
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);
            if (employee == null)
                throw new Exception($"لم يتم العثور على الموظف بالمعرف {request.EmployeeId}");

            // 2. حساب عدد الأيام
            int numberOfDays = (request.EndDate - request.StartDate).Days + 1;

            // 3. ⭐ التحقق من عدم وجود تداخل مع إجازات أخرى
            var existingLeaves = await _unitOfWork.Repository<Leave>().GetAllAsync();
            var hasOverlap = existingLeaves.Any(l => 
                l.EmployeeId == request.EmployeeId &&
                l.Status != "Rejected" &&
                ((request.StartDate >= l.StartDate && request.StartDate <= l.EndDate) ||
                 (request.EndDate >= l.StartDate && request.EndDate <= l.EndDate) ||
                 (request.StartDate <= l.StartDate && request.EndDate >= l.EndDate)));

            if (hasOverlap)
                throw new Exception("يوجد تداخل مع إجازة أخرى في نفس الفترة");

            // 4. إنشاء طلب الإجازة
            var leave = new Leave
            {
                EmployeeId = request.EmployeeId,
                LeaveType = request.LeaveType,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                NumberOfDays = numberOfDays,
                Reason = request.Reason,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Leave>().AddAsync(leave);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<LeaveDto>(leave);
        }
    }

    /// <summary>
    /// Handler للموافقة على الإجازة ⭐
    /// </summary>
    public class ApproveLeaveCommandHandler : IRequestHandler<ApproveLeaveCommand, LeaveDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ApproveLeaveCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<LeaveDto> Handle(ApproveLeaveCommand request, CancellationToken cancellationToken)
        {
            var leave = await _unitOfWork.Repository<Leave>().GetByIdAsync(request.LeaveId);
            if (leave == null)
                throw new Exception($"لم يتم العثور على الإجازة بالمعرف {request.LeaveId}");

            if (leave.Status != "Pending")
                throw new Exception($"لا يمكن الموافقة على إجازة بحالة {leave.Status}");

            // ⭐ تحديث حالة الإجازة
            leave.Status = "Approved";
            leave.ApprovalDate = DateTime.UtcNow;
            leave.ApprovedBy = request.ApprovedBy;
            leave.ApprovalNotes = request.ApprovalNotes;
            leave.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repository<Leave>().Update(leave);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<LeaveDto>(leave);
        }
    }

    /// <summary>
    /// Handler لرفض الإجازة
    /// </summary>
    public class RejectLeaveCommandHandler : IRequestHandler<RejectLeaveCommand, LeaveDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RejectLeaveCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<LeaveDto> Handle(RejectLeaveCommand request, CancellationToken cancellationToken)
        {
            var leave = await _unitOfWork.Repository<Leave>().GetByIdAsync(request.LeaveId);
            if (leave == null)
                throw new Exception($"لم يتم العثور على الإجازة بالمعرف {request.LeaveId}");

            if (leave.Status != "Pending")
                throw new Exception($"لا يمكن رفض إجازة بحالة {leave.Status}");

            leave.Status = "Rejected";
            leave.ApprovalDate = DateTime.UtcNow;
            leave.ApprovedBy = request.RejectedBy;
            leave.ApprovalNotes = request.RejectionReason;
            leave.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repository<Leave>().Update(leave);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<LeaveDto>(leave);
        }
    }

    /// <summary>
    /// Handler لتسجيل حضور الموظف مع حساب التأخير ⭐
    /// </summary>
    public class TakeEmployeeAttendanceCommandHandler : IRequestHandler<TakeEmployeeAttendanceCommand, EmployeeAttendanceDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TakeEmployeeAttendanceCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<EmployeeAttendanceDto> Handle(TakeEmployeeAttendanceCommand request, CancellationToken cancellationToken)
        {
            // التحقق من وجود الموظف
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);
            if (employee == null)
                throw new Exception($"لم يتم العثور على الموظف بالمعرف {request.EmployeeId}");

            // التحقق من عدم وجود سجل حضور لنفس اليوم
            var existingAttendances = await _unitOfWork.Repository<EmployeeAttendance>().GetAllAsync();
            var existingAttendance = existingAttendances.FirstOrDefault(a => 
                a.EmployeeId == request.EmployeeId && 
                a.Date.Date == request.Date.Date);

            if (existingAttendance != null)
                throw new Exception("تم تسجيل الحضور لهذا اليوم بالفعل");

            // ⭐ حساب التأخير (افتراض وقت الحضور الرسمي 8:00 صباحاً)
            var officialStartTime = new TimeSpan(8, 0, 0);
            bool isLate = false;
            int lateMinutes = 0;

            if (request.CheckInTime.HasValue && request.CheckInTime.Value > officialStartTime)
            {
                isLate = true;
                lateMinutes = (int)(request.CheckInTime.Value - officialStartTime).TotalMinutes;
            }

            var attendance = new EmployeeAttendance
            {
                EmployeeId = request.EmployeeId,
                Date = request.Date.Date,
                CheckInTime = request.CheckInTime,
                CheckOutTime = request.CheckOutTime,
                Status = request.Status,
                IsLate = isLate,
                LateMinutes = lateMinutes,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<EmployeeAttendance>().AddAsync(attendance);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<EmployeeAttendanceDto>(attendance);
        }
    }
}
