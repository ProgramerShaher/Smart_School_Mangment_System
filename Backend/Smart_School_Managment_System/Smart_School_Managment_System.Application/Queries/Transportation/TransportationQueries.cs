using MediatR;
using Smart_School_Managment_System.Application.DTOs.Transportation;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.Queries.Transportation
{
    // ================== BUS QUERIES ==================

    /// <summary>
    /// استعلام لجلب جميع الحافلات
    /// </summary>
    public class GetAllBusesQuery : IRequest<List<BusDto>>
    {
        /// <summary>
        /// فلتر اختياري للحالة (نشط، صيانة)
        /// </summary>
        public string Status { get; set; }
    }

    /// <summary>
    /// استعلام لجلب تفاصيل حافلة معينة
    /// </summary>
    public class GetBusByIdQuery : IRequest<BusDto>
    {
        public long Id { get; set; }
    }

    // ================== ROUTE QUERIES ==================

    /// <summary>
    /// استعلام لجلب جميع المسارات
    /// </summary>
    public class GetAllRoutesQuery : IRequest<List<RouteDto>>
    {
    }

    // ================== SUBSCRIPTION QUERIES ==================

    /// <summary>
    /// استعلام لجلب تفاصيل النقل الخاصة بطالب معين
    /// </summary>
    public class GetStudentTransportQuery : IRequest<TransportSubscriptionDto>
    {
        public long StudentId { get; set; }
    }

    /// <summary>
    /// استعلام لجلب جميع الطلاب المشتركين في حافلة معينة (قائمة الركاب)
    /// </summary>
    public class GetBusPassengersQuery : IRequest<List<TransportSubscriptionDto>>
    {
        public long BusId { get; set; }
    }
}
