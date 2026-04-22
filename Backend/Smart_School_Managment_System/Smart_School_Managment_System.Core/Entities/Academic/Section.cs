using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Students;
using TimetableNS = Smart_School_Managment_System.Core.Entities.Timetable;
using System.ComponentModel.DataAnnotations.Schema;

namespace Smart_School_Managment_System.Core.Entities.Academic
{
    /// <summary>
    /// كيان الشعبة - تقسيم داخل الصف
    /// مثال: الشعبة 1، الشعبة 2
    /// </summary>
    public class Section : EntityBase
    {
        /// <summary>
        /// اسم الشعبة (مثال: "Section 1", "الشعبة 1")
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string SectionName { get; set; }

        /// <summary>
        /// معرف الصف - Foreign Key
        /// </summary>
        [Required]
        public long ClassId { get; set; }

        /// <summary>
        /// رقم الغرفة/القاعة
        /// </summary>
        [MaxLength(50)]
        public string RoomNumber { get; set; }

        /// <summary>
        /// الحد الأقصى لعدد الطلاب في الشعبة (Legacy - use Capacity instead)
        /// </summary>
        public int MaxStudents { get; set; }

        /// <summary>
        /// الطاقة الاستيعابية للشعبة
        /// Maximum number of students allowed in this section
        /// </summary>
        [Required]
        [Range(1, 100)]
        public int Capacity { get; set; } = 30;

        /// <summary>
        /// عدد الطلاب المسجلين حالياً - خاصية محسوبة
        /// Computed from active enrollments
        /// </summary>
        [NotMapped]
        public int CurrentEnrollmentCount => 
            Enrollments?.Count(e => e.Status == Enums.EnrollmentStatus.Active) ?? 0;

        /// <summary>
        /// هل الشعبة ممتلئة؟
        /// Is the section at full capacity?
        /// </summary>
        [NotMapped]
        public bool IsFull => CurrentEnrollmentCount >= Capacity;

        // Navigation Properties

        /// <summary>
        /// الصف التابع له
        /// </summary>
        public virtual Stream Class { get; set; }

        /// <summary>
        /// تسجيلات الطلاب في هذه الشعبة
        /// </summary>
        public virtual ICollection<Enrollment> Enrollments { get; set; }

        /// <summary>
        /// الجداول الدراسية لهذه الشعبة
        /// </summary>
        public virtual ICollection<TimetableNS.TimetablePeriod> Timetables { get; set; }
    }
}
