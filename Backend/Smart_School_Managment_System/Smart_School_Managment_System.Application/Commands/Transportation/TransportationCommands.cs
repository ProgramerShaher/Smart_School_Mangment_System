using MediatR;
using Smart_School_Managment_System.Application.DTOs.Transportation;
using System;

namespace Smart_School_Managment_System.Application.Commands.Transportation
{
    // ================== BUS COMMANDS ==================

    /// <summary>
    /// أمر إنشاء حافلة جديدة
    /// </summary>
    public class CreateBusCommand : IRequest<BusDto>
    {
        /// <summary>
        /// رقم الحافلة
        /// </summary>
        public string BusNumber { get; set; }

        /// <summary>
        /// رقم اللوحة
        /// </summary>
        public string PlateNumber { get; set; }

        /// <summary>
        /// السعة
        /// </summary>
        public int Capacity { get; set; }

        /// <summary>
        /// اسم السائق
        /// </summary>
        public string DriverName { get; set; }

        /// <summary>
        /// رقم السائق
        /// </summary>
        public string DriverContact { get; set; }

        /// <summary>
        /// اسم المشرف
        /// </summary>
        public string SupervisorName { get; set; }
    }

    /// <summary>
    /// أمر تحديث بيانات الحافلة
    /// </summary>
    public class UpdateBusCommand : IRequest<BusDto>
    {
        public long Id { get; set; }
        public string DriverName { get; set; }
        public string DriverContact { get; set; }
        public string Status { get; set; }
        public string SupervisorName { get; set; }
    }

    /// <summary>
    /// أمر حذف حافلة
    /// </summary>
    public class DeleteBusCommand : IRequest<bool>
    {
        public long Id { get; set; }
    }

    // ================== ROUTE COMMANDS ==================

    /// <summary>
    /// أمر إنشاء مسار جديد
    /// </summary>
    public class CreateRouteCommand : IRequest<RouteDto>
    {
        public string RouteName { get; set; }
        public string StartPoint { get; set; }
        public string EndPoint { get; set; }
        public string Stops { get; set; }
        public decimal CostPerTerm { get; set; }
    }

    /// <summary>
    /// أمر حذف مسار
    /// </summary>
    public class DeleteRouteCommand : IRequest<bool>
    {
        public long Id { get; set; }
    }

    // ================== SUBSCRIPTION COMMANDS ==================

    /// <summary>
    /// أمر تسجيل طالب في النقل المدرسي
    /// </summary>
    public class AssignStudentToTransportCommand : IRequest<TransportSubscriptionDto>
    {
        /// <summary>
        /// معرف الطالب
        /// </summary>
        public long StudentId { get; set; }

        /// <summary>
        /// معرف الحافلة المختارة
        /// </summary>
        public long BusId { get; set; }

        /// <summary>
        /// معرف المسار المختار
        /// </summary>
        public long RouteId { get; set; }

        /// <summary>
        /// تاريخ بداية الاشتراك
        /// </summary>
        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// تاريخ نهاية الاشتراك
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// مكان الالتقاط
        /// </summary>
        public string PickupLocation { get; set; }

        /// <summary>
        /// مكان التوصيل
        /// </summary>
        public string DropOffLocation { get; set; }
    }

    /// <summary>
    /// أمر إلغاء اشتراك نقل
    /// </summary>
    public class RemoveStudentFromTransportCommand : IRequest<bool>
    {
        public long SubscriptionId { get; set; }
    }
}
