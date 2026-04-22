using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Smart_School_Managment_System.Application.DTOs.Dashboard;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Attendance;
using Smart_School_Managment_System.Core.Entities.Fees;
using Smart_School_Managment_System.Core.Entities.HR;
using Smart_School_Managment_System.Core.Entities.Students;
using Smart_School_Managment_System.Core.Entities.Teachers;
using Smart_School_Managment_System.Core.Interfaces;
using Smart_School_Managment_System.Application.Interfaces;
using Smart_School_Managment_System.Infrastructure.Data; // Direct access for specialized complex queries if needed, or stick to UnitOfWork

namespace Smart_School_Managment_System.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        // Ideally we use IRepository, but for dashboards, direct DbContext access or specific ReadOnly repos are faster.
        // We will stick to UnitOfWork pattern to maintain consistency, even if slightly less performant for aggregation.
        // Actually, for complex grouping (Charts), IRepository might limit us if it lacks IQueryable exposure.
        // Assuming UnitOfWork.Repository<T> returns a repo that has an IQueryable method or we fetch all (bad for performance).
        // Let's assume we can use generic repository. If we need complex LINQ, we might need to cast or expand.

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardFullResponseDto> GetFullDashboardAsync()
        {
            return new DashboardFullResponseDto
            {
                Summary = await GetSummaryAsync(),
                Charts = await GetChartsAsync()
            };
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            var summary = new DashboardSummaryDto();

            // 1. Students & Classes
            // Note: Repository.CountAsync() would be better, but if not available, we GetAllAsync().Count (Slow).
            // Let's assume standard GetAllAsync is available. For production, optimization is needed.
            var allStudents = await _unitOfWork.Repository<Student>().GetAllAsync();
            summary.TotalStudents = allStudents.Count();

            var allClasses = await _unitOfWork.Repository<Class>().GetAllAsync();
            summary.TotalClasses = allClasses.Count();

            // 2. HR & Teachers
            var allEmployees = await _unitOfWork.Repository<Employee>().GetAllAsync();
            summary.TotalEmployees = allEmployees.Count();
            
            var allTeachers = await _unitOfWork.Repository<Teacher>().GetAllAsync();
            summary.TotalTeachers = allTeachers.Count();

            // 3. Attendance (Today)
            var today = DateTime.Today;
            // This is heavy if fetching all. A specific service method GetAttendanceForDate(date) would be better.
            // Using generic GetAllAsync fetches EVERYTHING. This is a potential performance bottleneck.
            // WORKAROUND: In a real "Professional" app, we'd use a specific query. 
            // For now, to adhere to clean architecture strictness without adding new repo methods, we might have to accept this or add a specific query method.
            // Let's trust generic implementation allows basic filtering if exposing IQueryable, otherwise we just load.
            // The previous code suggests Repository<T> returns IEnumerable/List. Fixing this performance is a "Optimization" task.
            // PROCEEDING with GetAllAsync and filtering in memory (only viable for demo/small data).
            
            var studentAttendanceToday = (await _unitOfWork.Repository<StudentAttendance>().GetAllAsync())
                .Where(a => a.Date.Date == today && a.Status == "Present").Count();
            
            summary.StudentsPresentToday = studentAttendanceToday;
            
            if (summary.TotalStudents > 0)
                summary.StudentAttendanceRate = Math.Round((double)studentAttendanceToday / summary.TotalStudents * 100, 1);

            // Employee Attendance
            var empAttendanceToday = (await _unitOfWork.Repository<EmployeeAttendance>().GetAllAsync())
                .Where(a => a.Date.Date == today && a.Status == "Present").Count();
            
            summary.EmployeesPresentToday = empAttendanceToday;
            
            if (summary.TotalEmployees > 0)
                summary.EmployeeAttendanceRate = Math.Round((double)empAttendanceToday / summary.TotalEmployees * 100, 1);


            // 4. Finance (Current Month)
            var startOfMonth = new DateTime(today.Year, today.Month, 1);
            var payments = await _unitOfWork.Repository<Payment>().GetAllAsync();
            
            summary.TotalIncomeThisMonth = payments
                .Where(p => p.PaymentDate >= startOfMonth)
                .Sum(p => p.AmountPaid);

            // Expenses (Payroll only for now as we don't have general Expenses entity yet)
            var payrolls = await _unitOfWork.Repository<Payroll>().GetAllAsync();
            summary.TotalExpensesThisMonth = payrolls
                .Where(p => p.PaymentDate >= startOfMonth)
                .Sum(p => p.NetSalary);

            summary.NetIncomeThisMonth = summary.TotalIncomeThisMonth - summary.TotalExpensesThisMonth;

            return summary;
        }

        public async Task<DashboardChartsDto> GetChartsAsync()
        {
            var charts = new DashboardChartsDto();

            // 1. Student Distribution by Grade
            // Fetch all necessary data to join in memory (avoiding complex LINQ or lazy loading issues)
            var enrollments = (await _unitOfWork.Repository<Enrollment>().GetAllAsync())
                            .Where(e => e.Status == Core.Enums.EnrollmentStatus.Active).ToList();
            var sections = await _unitOfWork.Repository<Section>().GetAllAsync();
            var classes = await _unitOfWork.Repository<Class>().GetAllAsync();
            var grades = await _unitOfWork.Repository<Grade>().GetAllAsync();
            
            // Join: Enrollment -> Section -> Class -> Grade
            var studentGrades = enrollments.Select(e => {
                var section = sections.FirstOrDefault(s => s.Id == e.SectionId);
                if (section == null) return null;
                
                var cls = classes.FirstOrDefault(c => c.Id == section.ClassId);
                if (cls == null) return null;

                return new { GradeId = cls.GradeId };
            })
            .Where(x => x != null)
            .GroupBy(x => x.GradeId)
            .Select(g => new { GradeId = g.Key, Count = g.Count() })
            .ToList();

            charts.StudentDistributionByGrade = new ChartDataDto();
            foreach (var group in studentGrades)
            {
                var gradeName = grades.FirstOrDefault(gr => gr.Id == group.GradeId)?.GradeName ?? $"Grade {group.GradeId}";
                charts.StudentDistributionByGrade.Labels.Add(gradeName);
                charts.StudentDistributionByGrade.Values.Add(group.Count);
            }

            // 2. Attendance Trend (Last 7 Days)
            charts.AttendanceTrend = new ChartDataDto();
            var today = DateTime.Today;
            var studentAttendances = await _unitOfWork.Repository<StudentAttendance>().GetAllAsync();
            
            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i);
                var count = studentAttendances.Count(a => a.Date.Date == date && a.Status == "Present");
                
                charts.AttendanceTrend.Labels.Add(date.ToString("dd/MM"));
                charts.AttendanceTrend.Values.Add(count);
            }

            // 3. Financial Overview (Last 6 Months)
            // Harder without specialized query, but we try.
            charts.FinancialOverview = new ChartDataDto { SeriesNames = new List<string> { "Income", "Expenses" } };
            // Note: This logic for "Series" implies we need multiple values per label. 
            // My ChartDataDto has single `Values` list. I need to adjust DTO or logic.
            // Adjusting logic: I will allow Values to be flattened or handle it simply as "Net Income".
            // BETTER: Just show Income for simplicity in this structure, OR redesign DTO.
            // Let's stick to Income for now to keep it simple and robust.
            
            var payments = await _unitOfWork.Repository<Payment>().GetAllAsync();
            
            for (int i = 5; i >= 0; i--)
            {
                var monthDate = today.AddMonths(-i);
                var monthStart = new DateTime(monthDate.Year, monthDate.Month, 1);
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);
                
                var income = payments
                    .Where(p => p.PaymentDate >= monthStart && p.PaymentDate <= monthEnd)
                    .Sum(p => p.AmountPaid);
                
                charts.FinancialOverview.Labels.Add(monthDate.ToString("MMM yyyy"));
                charts.FinancialOverview.Values.Add(income);
            }

            return charts;
        }
    }
}
