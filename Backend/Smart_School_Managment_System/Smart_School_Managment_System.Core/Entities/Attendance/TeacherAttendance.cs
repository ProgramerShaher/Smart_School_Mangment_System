using System;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Teachers;

namespace Smart_School_Managment_System.Core.Entities.Attendance
{
    /// <summary>
    /// كيان حضور المعلم - تسجيل يومي لحضور المعلم
    /// </summary>
    public class TeacherAttendance : EntityBase
    {
        /// <summary>
        /// معرف المعلم - Foreign Key
        /// </summary>
        [Required]
        public long TeacherId { get; set; }

        /// <summary>
        /// تاريخ الحضور
        /// </summary>
        [Required]
        public DateTime Date { get; set; }

        /// <summary>
        /// حالة الحضور (حاضر، غائب، إجازة، مأمورية)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Status { get; set; }

        /// <summary>
        /// وقت الدخول
        /// </summary>
        public TimeSpan? CheckInTime { get; set; }

        /// <summary>
        /// وقت الخروج
        /// </summary>
        public TimeSpan? CheckOutTime { get; set; }

        /// <summary>
        /// ملاحظات إضافية
        /// </summary>
        [MaxLength(500)]
        public string Remarks { get; set; }

        // Navigation Properties

        /// <summary>
        /// المعلم المرتبط
        /// </summary>
        public virtual Teacher Teacher { get; set; }
    }
}
