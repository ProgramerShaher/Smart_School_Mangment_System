using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Enums;

namespace Smart_School_Managment_System.Core.Entities.Transportation
{
    /// <summary>
    /// كيان الحافلة - يمثل حافلة للنقل المدرسي
    /// </summary>
    public class Bus : EntityBase
    {
        /// <summary>
        /// رقم الحافلة (الرقم التعريفي في المدرسة)
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string BusNumber { get; set; }

        /// <summary>
        /// رقم اللوحة المرورية
        /// License Plate Number
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string PlateNumber { get; set; }

        /// <summary>
        /// موديل الباص
        /// Bus Model
        /// </summary>
        [MaxLength(100)]
        public string? Model { get; set; }

        /// <summary>
        /// سنة الصنع
        /// Manufacturing Year
        /// </summary>
        public int? Year { get; set; }

        /// <summary>
        /// سعة الحافلة (عدد المقاعد)
        /// </summary>
        [Required]
        public int Capacity { get; set; }

        /// <summary>
        /// الحالة الفنية للباص
        /// Bus Condition
        /// </summary>
        [Required]
        public BusCondition Condition { get; set; } = BusCondition.Good;

        /// <summary>
        /// حالة التشغيل
        /// Operational Status
        /// </summary>
        [Required]
        public BusStatus Status { get; set; } = BusStatus.Active;

        /// <summary>
        /// تاريخ آخر صيانة
        /// Last Maintenance Date
        /// </summary>
        public DateTime? LastMaintenanceDate { get; set; }

        /// <summary>
        /// تاريخ الصيانة القادمة
        /// Next Maintenance Date
        /// </summary>
        public DateTime? NextMaintenanceDate { get; set; }

        /// <summary>
        /// تاريخ انتهاء التأمين
        /// Insurance Expiry Date
        /// </summary>
        public DateTime? InsuranceExpiryDate { get; set; }

        /// <summary>
        /// اسم السائق
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string DriverName { get; set; }

        /// <summary>
        /// رقم هاتف السائق للتواصل
        /// </summary>
        [MaxLength(20)]
        public string? DriverContact { get; set; }

        /// <summary>
        /// اسم المشرف المرافق (اختياري)
        /// </summary>
        [MaxLength(100)]
        public string? SupervisorName { get; set; }

        // Navigation Properties

        /// <summary>
        /// اشتراكات الطلاب المخصصة لهذه الحافلة
        /// </summary>
        public virtual ICollection<TransportSubscription> TransportSubscriptions { get; set; }
    }
}
