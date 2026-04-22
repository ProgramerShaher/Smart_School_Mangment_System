using System;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.HR
{
    /// <summary>
    /// كيان حضور الموظف - يسجل حضور وانصراف الموظفين يومياً
    /// </summary>
    public class EmployeeAttendance : EntityBase
    {
        /// <summary>
        /// معرف الموظف - Foreign Key
        /// </summary>
        [Required]
        public long EmployeeId { get; set; }

        /// <summary>
        /// التاريخ
        /// </summary>
        [Required]
        public DateTime Date { get; set; }

        /// <summary>
        /// وقت الحضور
        /// </summary>
        public TimeSpan? CheckInTime { get; set; }

        /// <summary>
        /// وقت الانصراف
        /// </summary>
        public TimeSpan? CheckOutTime { get; set; }

        /// <summary>
        /// حالة الحضور (حاضر، غائب، متأخر، إجازة)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Status { get; set; }

        /// <summary>
        /// هل تأخر عن الحضور؟
        /// </summary>
        public bool IsLate { get; set; } = false;

        /// <summary>
        /// عدد دقائق التأخير
        /// </summary>
        public int LateMinutes { get; set; } = 0;

        /// <summary>
        /// ملاحظات
        /// </summary>
        [MaxLength(500)]
        public string Notes { get; set; }

        // Navigation Properties

        /// <summary>
        /// الموظف المرتبط
        /// </summary>
        public virtual Employee Employee { get; set; }
    }
}
