using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Academic;

namespace Smart_School_Managment_System.Core.Entities.Timetable
{
    /// <summary>
    /// كيان الجدول الدراسي - يمثل جدول شعبة في سنة دراسية
    /// </summary>
    public class Timetable : EntityBase
    {
        /// <summary>
        /// معرف الشعبة - Foreign Key
        /// </summary>
        [Required]
        public long SectionId { get; set; }

        /// <summary>
        /// معرف السنة الدراسية - Foreign Key
        /// </summary>
        [Required]
        public long AcademicYearId { get; set; }

        /// <summary>
        /// تاريخ بداية سريان الجدول
        /// </summary>
        [Required]
        public DateTime EffectiveFrom { get; set; }

        /// <summary>
        /// تاريخ نهاية سريان الجدول
        /// </summary>
        public DateTime? EffectiveTo { get; set; }

        /// <summary>
        /// الفصل الدراسي (الأول، الثاني)
        /// </summary>
        [MaxLength(50)]
        public string Semester { get; set; }

        // Navigation Properties

        /// <summary>
        /// الشعبة المرتبطة
        /// </summary>
        public virtual Section Section { get; set; }

        /// <summary>
        /// السنة الدراسية المرتبطة
        /// </summary>
        public virtual AcademicYear AcademicYear { get; set; }

        /// <summary>
        /// فترات الجدول (الحصص)
        /// </summary>
        public virtual ICollection<TimetablePeriod> TimetablePeriods { get; set; }
    }
}
