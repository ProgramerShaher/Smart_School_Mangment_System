using MediatR;
using Smart_School_Managment_System.Application.DTOs.HR;
using Smart_School_Managment_System.Core.Common;
using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.HR
{
    // ==================== DEPARTMENT QUERIES ====================
    public class GetAllDepartmentsQuery : IRequest<PaginatedResult<DepartmentDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class GetDepartmentByIdQuery : IRequest<DepartmentDto>
    {
        public long Id { get; set; }
    }

    // ==================== EMPLOYEE QUERIES ====================
    public class GetAllEmployeesQuery : IRequest<PaginatedResult<EmployeeListDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
        public long? DepartmentId { get; set; }
        public bool? IsActive { get; set; }
    }

    public class GetEmployeeByIdQuery : IRequest<EmployeeDetailDto>
    {
        public long Id { get; set; }
    }

    public class GetEmployeesByDepartmentQuery : IRequest<List<EmployeeListDto>>
    {
        public long DepartmentId { get; set; }
    }

    // ==================== SALARY QUERIES ====================
    public class GetEmployeeSalaryHistoryQuery : IRequest<SalaryHistoryDto>
    {
        public long EmployeeId { get; set; }
    }

    // ==================== PAYROLL QUERIES ====================
    public class GetPayrollByIdQuery : IRequest<PayrollDto>
    {
        public long Id { get; set; }
    }

    public class GetMonthlyPayrollReportQuery : IRequest<MonthlyPayrollReportDto>
    {
        public int Month { get; set; }
        public int Year { get; set; }
    }

    // ==================== LEAVE QUERIES ====================
    public class GetEmployeeLeavesQuery : IRequest<List<LeaveDto>>
    {
        public long EmployeeId { get; set; }
        public int? Year { get; set; }
        public string Status { get; set; }
    }

    public class GetLeaveBalanceQuery : IRequest<LeaveBalanceDto>
    {
        public long EmployeeId { get; set; }
        public int Year { get; set; }
    }

    // ==================== ATTENDANCE QUERY ====================
    public class GetEmployeeAttendanceReportQuery : IRequest<AttendanceReportDto>
    {
        public long EmployeeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
