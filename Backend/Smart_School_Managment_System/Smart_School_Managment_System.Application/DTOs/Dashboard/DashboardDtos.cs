using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.DTOs.Dashboard
{
    /// <summary>
    /// البيانات التجميعية للوحة القيادة
    /// </summary>
    public class DashboardSummaryDto
    {
        // === Basic Counts (الأعداد الأساسية) ===
        public int TotalStudents { get; set; }
        public int TotalEmployees { get; set; } // Teachers + Staff
        public int TotalTeachers { get; set; }
        public int TotalClasses { get; set; }

        // === Today's Status (حالة اليوم) ===
        public int StudentsPresentToday { get; set; }
        public int StudentsAbsentToday { get; set; }
        public double StudentAttendanceRate { get; set; } // Percentage

        public int EmployeesPresentToday { get; set; }
        public double EmployeeAttendanceRate { get; set; } // Percentage

        // === Finance (المالية - للشهر الحالي) ===
        public decimal TotalIncomeThisMonth { get; set; }
        public decimal TotalExpensesThisMonth { get; set; } // Assuming Payroll is expense
        public decimal NetIncomeThisMonth { get; set; }
        
        // === System Health (صحة النظام) ===
        public int ActiveUsers { get; set; }
        public int PendingNotifications { get; set; }
    }

    /// <summary>
    /// بيانات الرسوم البيانية
    /// </summary>
    public class DashboardChartsDto
    {
        /// <summary>
        /// توزيع الطلاب حسب المرحلة الدراسية (Pie Chart)
        /// </summary>
        public ChartDataDto StudentDistributionByGrade { get; set; }

        /// <summary>
        /// الحضور والغياب لآخر 7 أيام (Line Chart)
        /// </summary>
        public ChartDataDto AttendanceTrend { get; set; }

        /// <summary>
        /// الإيرادات مقابل المصروفات لآخر 6 أشهر (Bar Chart)
        /// </summary>
        public ChartDataDto FinancialOverview { get; set; }
    }

    /// <summary>
    /// نموذج بيانات الرسم البياني العام
    /// </summary>
    public class ChartDataDto
    {
        public List<string> Labels { get; set; } = new List<string>();
        public List<decimal> Values { get; set; } = new List<decimal>(); // Decimal covers count and money
        public List<string> SeriesNames { get; set; } = new List<string>(); // Optional for multi-series
    }

    /// <summary>
    /// الاستجابة الكاملة للوحة القيادة
    /// </summary>
    public class DashboardFullResponseDto
    {
        public DashboardSummaryDto Summary { get; set; }
        public DashboardChartsDto Charts { get; set; }
    }
}
