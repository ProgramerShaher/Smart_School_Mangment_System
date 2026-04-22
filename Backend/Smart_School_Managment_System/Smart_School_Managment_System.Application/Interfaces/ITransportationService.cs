using Smart_School_Managment_System.Application.DTOs.Transportation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Interfaces
{
    /// <summary>
    /// واجهة خدمة النقل
    /// Transportation Service Interface
    /// </summary>
    public interface ITransportationService
    {
        /// <summary>
        /// اشتراك طالب في النقل
        /// Subscribe student to transportation
        /// </summary>
        Task<TransportSubscriptionDto> SubscribeStudentAsync(long studentId, long routeId, long busId, string pickupPoint);

        /// <summary>
        /// إلغاء اشتراك النقل
        /// Cancel transportation subscription
        /// </summary>
        Task<TransportSubscriptionDto> CancelSubscriptionAsync(long subscriptionId, string reason);

        /// <summary>
        /// الحصول على الحافلات المتاحة
        /// Get available buses
        /// </summary>
        Task<List<BusDto>> GetAvailableBusesAsync();

        /// <summary>
        /// إحصائيات النقل
        /// Transportation statistics
        /// </summary>
        Task<TransportStatisticsDto> GetTransportStatisticsAsync();

        /// <summary>
        /// الحصول على طلاب مسار معين
        /// Get students by route
        /// </summary>
        Task<List<TransportSubscriptionDto>> GetStudentsByRouteAsync(long routeId);
    }
}
