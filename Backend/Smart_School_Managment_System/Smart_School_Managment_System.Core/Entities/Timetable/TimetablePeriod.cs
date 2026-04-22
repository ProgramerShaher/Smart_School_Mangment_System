using System;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Academic;
using Smart_School_Managment_System.Core.Entities.Teachers;

namespace Smart_School_Managment_System.Core.Entities.Timetable
{
    /// <summary>
    /// كيان فترة الجدول (الحصة الدراسية) - محسّن بإضافة Duration و PeriodType
    /// </summary>
    public class TimetablePeriod : EntityBase
    {
        /// <summary>
        /// معرف الجدول - Foreign Key
        /// </summary>
        [Required]
        public long TimetableId { get; set; }

        /// <summary>
        /// اليوم (الأحد، الاثنين، الثلاثاء، ...)
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string DayOfWeek { get; set; }

        /// <summary>
        /// رقم الحصة في اليوم (1، 2، 3، ...)
        /// </summary>
        [Required]
        public int PeriodNumber { get; set; }

        /// <summary>
        /// معرف المادة - Foreign Key
        /// </summary>
        [Required]
        public long SubjectId { get; set; }

        /// <summary>
        /// معرف المعلم - Foreign Key
        /// </summary>
        [Required]
        public long TeacherId { get; set; }

        /// <summary>
        /// وقت بداية الحصة
        /// </summary>
        [Required]
        public TimeSpan StartTime { get; set; }

        /// <summary>
        /// وقت نهاية الحصة
        /// </summary>
        [Required]
        public TimeSpan EndTime { get; set; }

        /// <summary>
        /// مدة الحصة بالدقائق - تحسين مقترح
        /// </summary>
        public int Duration { get; set; }

        /// <summary>
        /// نوع الحصة (محاضرة، معمل، تطبيق عملي) - تحسين مقترح
        /// </summary>
        [MaxLength(50)]
        public string PeriodType { get; set; }

        /// <summary>
        /// رقم القاعة/الغرفة
        /// </summary>
        [MaxLength(50)]
        public string RoomNumber { get; set; }

        // Navigation Properties

        /// <summary>
        /// الجدول المرتبط
        /// </summary>
        public virtual Timetable Timetable { get; set; }

        /// <summary>
        /// المادة المرتبطة
        /// </summary>
        public virtual Subject Subject { get; set; }

        /// <summary>
        /// المعلم المرتبط
        /// </summary>
        public virtual Teacher Teacher { get; set; }
    }
}
