using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.DTOs.HR;
using Smart_School_Managment_System.Application.Queries.HR;
using Smart_School_Managment_System.Core.Common;
using Smart_School_Managment_System.Core.Entities.HR;
using Smart_School_Managment_System.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.HR
{
    public class HRQueryHandlers :
        // Department Queries
        IRequestHandler<GetAllDepartmentsQuery, PaginatedResult<DepartmentDto>>,
        IRequestHandler<GetDepartmentByIdQuery, DepartmentDto>,
        // Employee Queries
        IRequestHandler<GetAllEmployeesQuery, PaginatedResult<EmployeeListDto>>,
        IRequestHandler<GetEmployeeByIdQuery, EmployeeDetailDto>,
        IRequestHandler<GetEmployeesByDepartmentQuery, List<EmployeeListDto>>,
        // Salary Queries
        IRequestHandler<GetEmployeeSalaryHistoryQuery, SalaryHistoryDto>,
        // Payroll Queries
        IRequestHandler<GetPayrollByIdQuery, PayrollDto>,
        IRequestHandler<GetMonthlyPayrollReportQuery, MonthlyPayrollReportDto>,
        // Leave Queries
        IRequestHandler<GetEmployeeLeavesQuery, List<LeaveDto>>,
        IRequestHandler<GetLeaveBalanceQuery, LeaveBalanceDto>,
        // Attendance Queries
        IRequestHandler<GetEmployeeAttendanceReportQuery, AttendanceReportDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public HRQueryHandlers(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // ==================== DEPARTMENT QUERIES ====================

        public async Task<PaginatedResult<DepartmentDto>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
        {
            var departments = await _unitOfWork.Repository<Department>().GetAllAsync();
            
            // In a real scenario, pagination should be done at DB level.
            // Simulating pagination for now using common logic
            var totalCount = departments.Count();
            var pagedDepartments = departments
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var dtos = _mapper.Map<List<DepartmentDto>>(pagedDepartments);
            return new PaginatedResult<DepartmentDto>(dtos, totalCount, request.PageNumber, request.PageSize);
        }

        public async Task<DepartmentDto> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
        {
            var department = await _unitOfWork.Repository<Department>().GetByIdAsync(request.Id);
            return _mapper.Map<DepartmentDto>(department);
        }

        // ==================== EMPLOYEE QUERIES ====================

        public async Task<PaginatedResult<EmployeeListDto>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            var employees = await _unitOfWork.Repository<Employee>().GetAllAsync();

            var filtered = employees.AsEnumerable();

            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                filtered = filtered.Where(e => 
                    e.FullName.Contains(request.SearchTerm) || 
                    e.EmployeeNumber.Contains(request.SearchTerm));
            }

            if (request.DepartmentId.HasValue)
            {
                filtered = filtered.Where(e => e.DepartmentId == request.DepartmentId);
            }

            var totalCount = filtered.Count();
            var paged = filtered
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var dtos = _mapper.Map<List<EmployeeListDto>>(paged);
            return new PaginatedResult<EmployeeListDto>(dtos, totalCount, request.PageNumber, request.PageSize);
        }

        public async Task<EmployeeDetailDto> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.Id);
            if (employee == null) return null;

            var dto = _mapper.Map<EmployeeDetailDto>(employee);

            // Fetch current salary manually if not lazy loaded or mapped
            var salaries = await _unitOfWork.Repository<Salary>().GetAllAsync(); // Should filter by employee
            var currentSalary = salaries
                .Where(s => s.EmployeeId == request.Id && s.EffectiveFrom <= System.DateTime.Now && (s.EffectiveTo == null || s.EffectiveTo >= System.DateTime.Now))
                .OrderByDescending(s => s.EffectiveFrom)
                .FirstOrDefault();

            if (currentSalary != null)
            {
                dto.CurrentSalary = _mapper.Map<SalaryDto>(currentSalary);
            }

            return dto;
        }

        public async Task<List<EmployeeListDto>> Handle(GetEmployeesByDepartmentQuery request, CancellationToken cancellationToken)
        {
            var employees = await _unitOfWork.Repository<Employee>().GetAllAsync();
            var deptEmployees = employees.Where(e => e.DepartmentId == request.DepartmentId).ToList();
            return _mapper.Map<List<EmployeeListDto>>(deptEmployees);
        }

        // ==================== SALARY QUERIES ====================

        public async Task<SalaryHistoryDto> Handle(GetEmployeeSalaryHistoryQuery request, CancellationToken cancellationToken)
        {
            var salaries = await _unitOfWork.Repository<Salary>().GetAllAsync();
            var empSalaries = salaries
                .Where(s => s.EmployeeId == request.EmployeeId)
                .OrderByDescending(s => s.EffectiveFrom)
                .ToList();

            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);

            return new SalaryHistoryDto
            {
                EmployeeId = request.EmployeeId,
                EmployeeName = employee?.FullName ?? "Unknown",
                Salaries = _mapper.Map<List<SalaryDto>>(empSalaries)
            };
        }

        // ==================== PAYROLL QUERIES ====================

        public async Task<PayrollDto> Handle(GetPayrollByIdQuery request, CancellationToken cancellationToken)
        {
            var payroll = await _unitOfWork.Repository<Payroll>().GetByIdAsync(request.Id);
            return _mapper.Map<PayrollDto>(payroll);
        }

        public async Task<MonthlyPayrollReportDto> Handle(GetMonthlyPayrollReportQuery request, CancellationToken cancellationToken)
        {
            var payrolls = await _unitOfWork.Repository<Payroll>().GetAllAsync();
            var monthlyPayrolls = payrolls
                .Where(p => p.Month == request.Month && p.Year == request.Year)
                .ToList();

            var summary = new PayrollSummaryDto
            {
                Month = request.Month,
                Year = request.Year,
                TotalEmployees = monthlyPayrolls.Count,
                PaidCount = monthlyPayrolls.Count(p => p.Status == "Paid"),
                PendingCount = monthlyPayrolls.Count(p => p.Status == "Pending"),
                TotalGrossSalary = monthlyPayrolls.Sum(p => p.GrossSalary),
                TotalDeductions = monthlyPayrolls.Sum(p => p.Deductions),
                TotalNetSalary = monthlyPayrolls.Sum(p => p.NetSalary)
            };

            return new MonthlyPayrollReportDto
            {
                Month = request.Month,
                Year = request.Year,
                MonthName = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(request.Month),
                Payrolls = _mapper.Map<List<PayrollDto>>(monthlyPayrolls),
                Summary = summary
            };
        }

        // ==================== LEAVE QUERIES ====================

        public async Task<List<LeaveDto>> Handle(GetEmployeeLeavesQuery request, CancellationToken cancellationToken)
        {
            var leaves = await _unitOfWork.Repository<Leave>().GetAllAsync();
            var query = leaves.Where(l => l.EmployeeId == request.EmployeeId);

            if (request.Year.HasValue)
            {
                query = query.Where(l => l.StartDate.Year == request.Year.Value);
            }

            if (!string.IsNullOrEmpty(request.Status))
            {
                query = query.Where(l => l.Status == request.Status);
            }

            return _mapper.Map<List<LeaveDto>>(query.OrderByDescending(l => l.StartDate).ToList());
        }

        public async Task<LeaveBalanceDto> Handle(GetLeaveBalanceQuery request, CancellationToken cancellationToken)
        {
            // Simple logic assuming fixed balance for now. In real app, this might come from Employee Contract or Policy entity.
            
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);
            var leaves = await _unitOfWork.Repository<Leave>().GetAllAsync();
            
            var currentYearLeaves = leaves
                .Where(l => l.EmployeeId == request.EmployeeId && l.StartDate.Year == request.Year && l.Status == "Approved")
                .ToList();

            int annualTotal = 21; // Example default
            int annualUsed = currentYearLeaves.Where(l => l.LeaveType == "Annual").Sum(l => l.NumberOfDays);
            int sickUsed = currentYearLeaves.Where(l => l.LeaveType == "Sick").Sum(l => l.NumberOfDays);
            int emergencyUsed = currentYearLeaves.Where(l => l.LeaveType == "Emergency").Sum(l => l.NumberOfDays);
            int totalUsed = currentYearLeaves.Sum(l => l.NumberOfDays);

            return new LeaveBalanceDto
            {
                EmployeeId = request.EmployeeId,
                EmployeeName = employee?.FullName ?? "Unknown",
                AnnualLeaveTotal = annualTotal,
                AnnualLeaveUsed = annualUsed,
                AnnualLeaveRemaining = annualTotal - annualUsed,
                SickLeaveUsed = sickUsed,
                EmergencyLeaveUsed = emergencyUsed,
                TotalLeavesThisYear = totalUsed
            };
        }

        // ==================== ATTENDANCE REPORTS ====================

        public async Task<AttendanceReportDto> Handle(GetEmployeeAttendanceReportQuery request, CancellationToken cancellationToken)
        {
            var attendances = await _unitOfWork.Repository<EmployeeAttendance>().GetAllAsync();
            var empAttendances = attendances
                .Where(a => a.EmployeeId == request.EmployeeId && a.Date >= request.FromDate && a.Date <= request.ToDate)
                .OrderBy(a => a.Date)
                .ToList();

            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);

            int totalDays = (request.ToDate - request.FromDate).Days + 1;
            int presentDays = empAttendances.Count(a => a.Status == "Present" || a.Status == "Late");
            int lateDays = empAttendances.Count(a => a.IsLate);
            int absentDays = empAttendances.Count(a => a.Status == "Absent");
            
            // We could check Leaves table to fill "LeaveDays" correctly
            int leaveDays = empAttendances.Count(a => a.Status == "Leave");

            return new AttendanceReportDto
            {
                EmployeeId = request.EmployeeId,
                EmployeeName = employee?.FullName ?? "Unknown",
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                TotalDays = totalDays,
                PresentDays = presentDays,
                AbsentDays = absentDays,
                LateDays = lateDays,
                LeaveDays = leaveDays,
                AttendancePercentage = totalDays > 0 ? (decimal)presentDays / totalDays * 100 : 0,
                Attendances = _mapper.Map<List<EmployeeAttendanceDto>>(empAttendances)
            };
        }
    }
}
