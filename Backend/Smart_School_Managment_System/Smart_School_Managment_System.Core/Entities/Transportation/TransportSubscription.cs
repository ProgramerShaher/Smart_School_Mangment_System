using System;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Students;

namespace Smart_School_Managment_System.Core.Entities.Transportation
{
    /// <summary>
    /// كيان اشتراك النقل - يربط الطالب بحافلة ومسار محدد
    /// </summary>
    public class TransportSubscription : EntityBase
    {
        /// <summary>
        /// معرف الطالب المشترك
        /// </summary>
        [Required]
        public long StudentId { get; set; }

        /// <summary>
        /// معرف المسار المختار
        /// </summary>
        [Required]
        public long RouteId { get; set; }

        /// <summary>
        /// معرف الحافلة المخصصة
        /// </summary>
        [Required]
        public long BusId { get; set; }

        /// <summary>
        /// تاريخ بداية الاشتراك
        /// </summary>
        [Required]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// تاريخ نهاية الاشتراك
        /// </summary>
        [Required]
        public DateTime EndDate { get; set; }

        /// <summary>
        /// موقع الالتقاط المحدد للطالب
        /// </summary>
        [MaxLength(200)]
        public string PickupLocation { get; set; }

        /// <summary>
        /// موقع التوصيل المحدد للطالب
        /// </summary>
        [MaxLength(200)]
        public string DropOffLocation { get; set; }

        // Navigation Properties

        /// <summary>
        /// الطالب المشترك
        /// </summary>
        public virtual Student Student { get; set; }

        /// <summary>
        /// المسار المرتبط
        /// </summary>
        public virtual Route Route { get; set; }

        /// <summary>
        /// الحافلة المرتبطة
        /// </summary>
        public virtual Bus Bus { get; set; }
    }
}
