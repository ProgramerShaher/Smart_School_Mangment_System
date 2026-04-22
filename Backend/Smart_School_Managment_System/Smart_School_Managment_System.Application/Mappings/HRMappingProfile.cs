using AutoMapper;
using Smart_School_Managment_System.Application.Commands.HR;
using Smart_School_Managment_System.Application.DTOs.HR;
using Smart_School_Managment_System.Core.Entities.HR;
using System.Globalization;

namespace Smart_School_Managment_System.Application.Mappings
{
    public class HRMappingProfile : Profile
    {
        public HRMappingProfile()
        {
            // Department Mappings
            CreateMap<Department, DepartmentDto>()
                .ForMember(dest => dest.EmployeeCount, opt => opt.MapFrom(src => src.Employees != null ? src.Employees.Count : 0));
            CreateMap<CreateDepartmentCommand, Department>();
            CreateMap<UpdateDepartmentCommand, Department>();

            // Employee Mappings
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.DepartmentName : ""));

            CreateMap<Employee, EmployeeListDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.DepartmentName : ""));

            CreateMap<Employee, EmployeeDetailDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.DepartmentName : ""));

            CreateMap<CreateEmployeeCommand, Employee>();
            CreateMap<UpdateEmployeeCommand, Employee>();

            // Salary Mappings
            CreateMap<Salary, SalaryDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee != null ? src.Employee.FullName : ""));
            CreateMap<CreateSalaryCommand, Salary>()
                .ForMember(dest => dest.NetSalary, opt => opt.MapFrom(src => src.BasicSalary + src.Allowances - src.Deductions));

            // Payroll Mappings
            CreateMap<Payroll, PayrollDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee != null ? src.Employee.FullName : ""))
                .ForMember(dest => dest.EmployeeNumber, opt => opt.MapFrom(src => src.Employee != null ? src.Employee.EmployeeNumber : ""))
                .ForMember(dest => dest.MonthName, opt => opt.MapFrom(src => 
                    CultureInfo.GetCultureInfo("ar-SA").DateTimeFormat.GetMonthName(src.Month)));

            // Leave Mappings
            CreateMap<Leave, LeaveDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee != null ? src.Employee.FullName : ""));

            // Attendance Mappings
            CreateMap<EmployeeAttendance, EmployeeAttendanceDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee != null ? src.Employee.FullName : ""));
        }
    }
}
