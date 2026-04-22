using MediatR;
using Smart_School_Managment_System.Application.DTOs.HR;
using Smart_School_Managment_System.Core.Common;

namespace Smart_School_Managment_System.Application.Commands.HR
{
    // ==================== DEPARTMENT COMMANDS ====================
    public class CreateDepartmentCommand : IRequest<DepartmentDto>
    {
        public string DepartmentName { get; set; }
        public string Description { get; set; }
        public long? ManagerId { get; set; }
    }

    public class UpdateDepartmentCommand : IRequest<DepartmentDto>
    {
        public long Id { get; set; }
        public string DepartmentName { get; set; }
        public string Description { get; set; }
        public long? ManagerId { get; set; }
    }

    public class DeleteDepartmentCommand : IRequest<bool>
    {
        public long Id { get; set; }
    }

    // ==================== EMPLOYEE COMMANDS ====================
    public class CreateEmployeeCommand : IRequest<EmployeeDto>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public System.DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string EmployeeNumber { get; set; }
        public string Position { get; set; }
        public long DepartmentId { get; set; }
        public System.DateTime HireDate { get; set; }
        public string NationalId { get; set; }
        public string ContractType { get; set; }
    }

    public class UpdateEmployeeCommand : IRequest<EmployeeDto>
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public System.DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Position { get; set; }
        public long DepartmentId { get; set; }
        public string ContractType { get; set; }
    }

    public class DeleteEmployeeCommand : IRequest<bool>
    {
        public long Id { get; set; }
    }

    // ==================== SALARY COMMANDS ====================
    public class CreateSalaryCommand : IRequest<SalaryDto>
    {
        public long EmployeeId { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public System.DateTime EffectiveFrom { get; set; }
    }

    public class UpdateSalaryCommand : IRequest<SalaryDto>
    {
        public long Id { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
    }

    // ==================== PAYROLL COMMANDS ====================
    public class GeneratePayrollCommand : IRequest<PayrollDto>
    {
        public long EmployeeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal? BonusAmount { get; set; }
        public decimal? ExtraDeductions { get; set; }
        public string PaymentMethod { get; set; }
    }

    // ==================== LEAVE COMMANDS ====================
    public class CreateLeaveRequestCommand : IRequest<LeaveDto>
    {
        public long EmployeeId { get; set; }
        public string LeaveType { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Reason { get; set; }
    }

    public class ApproveLeaveCommand : IRequest<LeaveDto>
    {
        public long LeaveId { get; set; }
        public long ApprovedBy { get; set; }
        public string ApprovalNotes { get; set; }
    }

    public class RejectLeaveCommand : IRequest<LeaveDto>
    {
        public long LeaveId { get; set; }
        public long RejectedBy { get; set; }
        public string RejectionReason { get; set; }
    }

    // ==================== ATTENDANCE COMMAND ====================
    public class TakeEmployeeAttendanceCommand : IRequest<EmployeeAttendanceDto>
    {
        public long EmployeeId { get; set; }
        public System.DateTime Date { get; set; }
        public System.TimeSpan? CheckInTime { get; set; }
        public System.TimeSpan? CheckOutTime { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }
}
