using System;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Academic;

namespace Smart_School_Managment_System.Core.Entities.Exams
{
    /// <summary>
    /// كيان جدول الامتحان - يحدد موعد امتحان مادة معينة
    /// </summary>
    public class ExamSchedule : EntityBase
    {
        /// <summary>
        /// معرف الامتحان - Foreign Key
        /// </summary>
        [Required]
        public long ExamId { get; set; }

        /// <summary>
        /// معرف المادة - Foreign Key
        /// </summary>
        [Required]
        public long SubjectId { get; set; }

        /// <summary>
        /// تاريخ الامتحان
        /// </summary>
        [Required]
        public DateTime ExamDate { get; set; }

        /// <summary>
        /// وقت بداية الامتحان
        /// </summary>
        [Required]
        public TimeSpan StartTime { get; set; }

        /// <summary>
        /// وقت نهاية الامتحان
        /// </summary>
        [Required]
        public TimeSpan EndTime { get; set; }

        /// <summary>
        /// رقم القاعة/الغرفة
        /// </summary>
        [MaxLength(50)]
        public string RoomNumber { get; set; }

        /// <summary>
        /// مدة الامتحان بالدقائق
        /// </summary>
        public int Duration { get; set; }

        // Navigation Properties

        /// <summary>
        /// الامتحان المرتبط
        /// </summary>
        public virtual Exam Exam { get; set; }

        /// <summary>
        /// المادة المرتبطة
        /// </summary>
        public virtual Subject Subject { get; set; }
    }
}
