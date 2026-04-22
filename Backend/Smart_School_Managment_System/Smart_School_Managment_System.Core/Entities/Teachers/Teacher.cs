using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Attendance;
using TimetableNS = Smart_School_Managment_System.Core.Entities.Timetable;

namespace Smart_School_Managment_System.Core.Entities.Teachers
{
    /// <summary>
    /// كيان المعلم - يرث من PersonBase
    /// يحتوي على معلومات المعلم الوظيفية والأكاديمية
    /// </summary>
    public class Teacher : PersonBase
    {
        /// <summary>
        /// تاريخ التوظيف
        /// </summary>
        [Required]
        public DateTime HireDate { get; set; }

        /// <summary>
        /// المؤهل العلمي (بكالوريوس، ماجستير، دكتوراه)
        /// </summary>
        [MaxLength(100)]
        public string Qualification { get; set; }

        /// <summary>
        /// التخصص الأكاديمي
        /// </summary>
        [MaxLength(100)]
        public string Specialization { get; set; }

        /// <summary>
        /// رقم الموظف - فريد
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string EmployeeNumber { get; set; }

        /// <summary>
        /// الراتب الشهري
        /// </summary>
        public decimal Salary { get; set; }

        /// <summary>
        /// الرقم الوطني/الهوية
        /// </summary>
        [MaxLength(50)]
        public string NationalId { get; set; }

        // Navigation Properties

        /// <summary>
        /// المواد التي يدرسها المعلم
        /// </summary>
        public virtual ICollection<TeacherSubject> TeacherSubjects { get; set; }

        /// <summary>
        /// سجلات حضور المعلم
        /// </summary>
        public virtual ICollection<TeacherAttendance> Attendances { get; set; }

        /// <summary>
        /// فترات الجدول الدراسي للمعلم
        /// </summary>
        public virtual ICollection<TimetableNS.TimetablePeriod> TimetablePeriods { get; set; }
    }
}
