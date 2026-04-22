using System;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Students;

namespace Smart_School_Managment_System.Core.Entities.Attendance
{
    /// <summary>
    /// كيان حضور الطالب - تسجيل يومي لحضور الطالب
    /// </summary>
    public class StudentAttendance : EntityBase
    {
        /// <summary>
        /// معرف الطالب - Foreign Key
        /// </summary>
        [Required]
        public long StudentId { get; set; }

        /// <summary>
        /// تاريخ الحضور
        /// </summary>
        [Required]
        public DateTime Date { get; set; }

        /// <summary>
        /// حالة الحضور (حاضر، غائب، متأخر، غياب بعذر)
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
        /// الطالب المرتبط
        /// </summary>
        public virtual Student Student { get; set; }
    }
}
