using AutoMapper;
using MediatR;
using Smart_School_Managment_System.Application.Commands.HR;
using Smart_School_Managment_System.Application.DTOs.HR;
using Smart_School_Managment_System.Core.Entities.HR;
using Smart_School_Managment_System.Core.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Handlers.HR
{
    public class HRBasicCommandHandlers :
        // Department Handlers
        IRequestHandler<CreateDepartmentCommand, DepartmentDto>,
        IRequestHandler<UpdateDepartmentCommand, DepartmentDto>,
        IRequestHandler<DeleteDepartmentCommand, bool>,
        // Employee Handlers
        IRequestHandler<CreateEmployeeCommand, EmployeeDto>,
        IRequestHandler<UpdateEmployeeCommand, EmployeeDto>,
        IRequestHandler<DeleteEmployeeCommand, bool>,
        // Salary Handlers
        IRequestHandler<CreateSalaryCommand, SalaryDto>,
        IRequestHandler<UpdateSalaryCommand, SalaryDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public HRBasicCommandHandlers(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // ==================== DEPARTMENT HANDLERS ====================

        public async Task<DepartmentDto> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = _mapper.Map<Department>(request);
            await _unitOfWork.Repository<Department>().AddAsync(department);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<DepartmentDto>(department);
        }

        public async Task<DepartmentDto> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = await _unitOfWork.Repository<Department>().GetByIdAsync(request.Id);
            if (department == null) throw new Exception("القسم غير موجود");

            _mapper.Map(request, department);
            _unitOfWork.Repository<Department>().Update(department);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<DepartmentDto>(department);
        }

        public async Task<bool> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = await _unitOfWork.Repository<Department>().GetByIdAsync(request.Id);
            if (department == null) return false;

            // Check if department has employees logic could be here (usually handled by database constraints/Restict)
            // But we can check manually if needed:
            // if (department.Employees != null && department.Employees.Any()) throw ...

            _unitOfWork.Repository<Department>().Delete(department);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // ==================== EMPLOYEE HANDLERS ====================

        public async Task<EmployeeDto> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = _mapper.Map<Employee>(request);
            // Default active status or specific logic
            await _unitOfWork.Repository<Employee>().AddAsync(employee);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task<EmployeeDto> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.Id);
            if (employee == null) throw new Exception("الموظف غير موجود");

            _mapper.Map(request, employee);
            _unitOfWork.Repository<Employee>().Update(employee);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            var employee = await _unitOfWork.Repository<Employee>().GetByIdAsync(request.Id);
            if (employee == null) return false;

            _unitOfWork.Repository<Employee>().Delete(employee);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        // ==================== SALARY HANDLERS ====================

        public async Task<SalaryDto> Handle(CreateSalaryCommand request, CancellationToken cancellationToken)
        {
            // First, close previous active salary if exists (logic depends on requirements, assuming simply adding new record)
            // Or updating effective dates of previous salaries...
            // For simplicity, we just add the new salary structure.

            var salary = _mapper.Map<Salary>(request);
            // Ensure net salary is calculated if not handled in mapper
            if (salary.NetSalary == 0)
            {
                salary.NetSalary = salary.BasicSalary + salary.Allowances - salary.Deductions;
            }

            await _unitOfWork.Repository<Salary>().AddAsync(salary);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<SalaryDto>(salary);
        }

        public async Task<SalaryDto> Handle(UpdateSalaryCommand request, CancellationToken cancellationToken)
        {
            var salary = await _unitOfWork.Repository<Salary>().GetByIdAsync(request.Id);
            if (salary == null) throw new Exception("سجل الراتب غير موجود");

            salary.BasicSalary = request.BasicSalary;
            salary.Allowances = request.Allowances;
            salary.Deductions = request.Deductions;
            salary.NetSalary = request.BasicSalary + request.Allowances - request.Deductions;
            
            _unitOfWork.Repository<Salary>().Update(salary);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<SalaryDto>(salary);
        }
    }
}
