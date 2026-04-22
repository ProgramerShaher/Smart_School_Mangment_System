using System.Threading.Tasks;
using Smart_School_Managment_System.Application.DTOs.Dashboard;

namespace Smart_School_Managment_System.Application.Interfaces
{
    public interface IDashboardService
    {
        /// <summary>
        /// الحصول على ملخص البيانات في الوقت الفعلي
        /// </summary>
        Task<DashboardSummaryDto> GetSummaryAsync();

        /// <summary>
        /// الحصول على بيانات الرسوم البيانية
        /// </summary>
        Task<DashboardChartsDto> GetChartsAsync();

        /// <summary>
        /// الحصول على لوحة القيادة الكاملة
        /// </summary>
        Task<DashboardFullResponseDto> GetFullDashboardAsync();
    }
}
