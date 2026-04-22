using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.DTOs.HR
{
    // ==================== DEPARTMENT DTOs ====================

    public class DepartmentDto
    {
        public long Id { get; set; }
        public string DepartmentName { get; set; }
        public string Description { get; set; }
        public long? ManagerId { get; set; }
        public int EmployeeCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateDepartmentDto
    {
        public string DepartmentName { get; set; }
        public string Description { get; set; }
        public long? ManagerId { get; set; }
    }

    public class UpdateDepartmentDto
    {
        public long Id { get; set; }
        public string DepartmentName { get; set; }
        public string Description { get; set; }
        public long? ManagerId { get; set; }
    }

    // ==================== EMPLOYEE DTOs ====================

    public class EmployeeDto
    {
        public long Id { get; set; }
        public string EmployeeNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Position { get; set; }
        public long DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public DateTime HireDate { get; set; }
        public string ContractType { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateEmployeeDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string EmployeeNumber { get; set; }
        public string Position { get; set; }
        public long DepartmentId { get; set; }
        public DateTime HireDate { get; set; }
        public string NationalId { get; set; }
        public string ContractType { get; set; }
    }

    public class UpdateEmployeeDto
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Position { get; set; }
        public long DepartmentId { get; set; }
        public string ContractType { get; set; }
    }

    public class EmployeeListDto
    {
        public long Id { get; set; }
        public string EmployeeNumber { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public string DepartmentName { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
    }

    public class EmployeeDetailDto
    {
        public long Id { get; set; }
        public string EmployeeNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Position { get; set; }
        public long DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public DateTime HireDate { get; set; }
        public string NationalId { get; set; }
        public string ContractType { get; set; }
        public SalaryDto CurrentSalary { get; set; }
        public int TotalLeaves { get; set; }
        public int PendingLeaves { get; set; }
        public decimal AttendanceRate { get; set; }
    }

    // ==================== SALARY DTOs ====================

    public class SalaryDto
    {
        public long Id { get; set; }
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsCurrent { get; set; }
    }

    public class CreateSalaryDto
    {
        public long EmployeeId { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public DateTime EffectiveFrom { get; set; }
    }

    public class UpdateSalaryDto
    {
        public long Id { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
    }

    public class SalaryHistoryDto
    {
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public List<SalaryDto> Salaries { get; set; }
    }

    // ==================== PAYROLL DTOs ====================

    public class PayrollDto
    {
        public long Id { get; set; }
        public long EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeNumber { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public string MonthName { get; set; }
        public decimal GrossSalary { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class GeneratePayrollDto
    {
        public long EmployeeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal? BonusAmount { get; set; }
        public decimal? ExtraDeductions { get; set; }
        public string PaymentMethod { get; set; }
    }

    public class PayrollSummaryDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public int TotalEmployees { get; set; }
        public int PaidCount { get; set; }
        public int PendingCount { get; set; }
        public decimal TotalGrossSalary { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal TotalNetSalary { get; set; }
    }

    public class MonthlyPayrollReportDto
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public string MonthName { get; set; }
        public List<PayrollDto> Payrolls { get; set; }
        public PayrollSummaryDto Summary { get; set; }
    }
}
