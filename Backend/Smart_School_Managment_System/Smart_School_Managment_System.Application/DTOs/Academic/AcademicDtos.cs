using System;
using System.Collections.Generic;

namespace Smart_School_Managment_System.Application.DTOs.Academic
{
    #region Academic Year DTOs

    /// <summary>
    /// كائن نقل البيانات لعرض معلومات السنة الدراسية
    /// يستخدم لإرجاع بيانات السنة الدراسية من API
    /// </summary>
    public class AcademicYearDto
    {
        /// <summary>
        /// المعرف الفريد للسنة الدراسية
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// اسم السنة الدراسية (مثال: "2024-2025")
        /// </summary>
        public string YearName { get; set; }

        /// <summary>
        /// تاريخ بداية السنة الدراسية
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// تاريخ نهاية السنة الدراسية
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// هل هذه هي السنة الدراسية الحالية؟
        /// </summary>
        public bool IsCurrent { get; set; }

        /// <summary>
        /// حالة نشاط السنة الدراسية
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// تاريخ إنشاء السجل
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// كائن نقل البيانات لإنشاء سنة دراسية جديدة
    /// </summary>
    public class CreateAcademicYearDto
    {
        /// <summary>
        /// اسم السنة الدراسية (مطلوب) - مثال: "2025-2026"
        /// </summary>
        public string YearName { get; set; }

        /// <summary>
        /// تاريخ بداية السنة الدراسية (مطلوب)
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// تاريخ نهاية السنة الدراسية (مطلوب)
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// هل هذه هي السنة الدراسية الحالية؟ (افتراضي: false)
        /// </summary>
        public bool IsCurrent { get; set; } = false;
    }

    /// <summary>
    /// كائن نقل البيانات لتحديث حالة السنة الدراسية
    /// </summary>
    public class UpdateAcademicYearDto
    {
        /// <summary>
        /// المعرف الفريد للسنة الدراسية (مطلوب)
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// هل هذه هي السنة الدراسية الحالية؟
        /// </summary>
        public bool? IsCurrent { get; set; }

        /// <summary>
        /// حالة نشاط السنة الدراسية (فعال/مغلق)
        /// </summary>
        public bool? IsActive { get; set; }
    }

    #endregion

    #region Semester DTOs

    /// <summary>
    /// كائن نقل البيانات لعرض معلومات الفصل الدراسي
    /// </summary>
    public class SemesterDto
    {
        /// <summary>
        /// المعرف الفريد للفصل الدراسي
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// اسم الفصل الدراسي (مثال: "الفصل الأول", "الترم الثاني")
        /// </summary>
        public string SemesterName { get; set; }

        /// <summary>
        /// معرف السنة الدراسية المرتبطة
        /// </summary>
        public long AcademicYearId { get; set; }

        /// <summary>
        /// اسم السنة الدراسية المرتبطة
        /// </summary>
        public string AcademicYearName { get; set; }

        /// <summary>
        /// تاريخ بداية الفصل الدراسي
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// تاريخ نهاية الفصل الدراسي
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// حالة نشاط الفصل الدراسي
        /// </summary>
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// كائن نقل البيانات لإنشاء فصل دراسي جديد
    /// </summary>
    public class CreateSemesterDto
    {
        /// <summary>
        /// اسم الفصل الدراسي (مطلوب) - مثال: "الفصل الأول"
        /// </summary>
        public string SemesterName { get; set; }

        /// <summary>
        /// معرف السنة الدراسية (مطلوب)
        /// </summary>
        public long AcademicYearId { get; set; }

        /// <summary>
        /// تاريخ بداية الفصل الدراسي (مطلوب)
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// تاريخ نهاية الفصل الدراسي (مطلوب)
        /// </summary>
        public DateTime EndDate { get; set; }
    }

    #endregion

    #region Grade (Level) DTOs

    /// <summary>
    /// كائن نقل البيانات لعرض معلومات المرحلة الدراسية
    /// </summary>
    public class GradeDto
    {
        /// <summary>
        /// المعرف الفريد للمرحلة الدراسية
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// اسم المرحلة (مثال: "الصف الأول", "Grade 1")
        /// </summary>
        public string GradeName { get; set; }

        /// <summary>
        /// رقم المرحلة (1, 2, 3, ...)
        /// </summary>
        public int GradeLevel { get; set; }

        /// <summary>
        /// وصف المرحلة الدراسية
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// حالة نشاط المرحلة
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// عدد الصفوف التابعة لهذه المرحلة
        /// </summary>
        public int ClassesCount { get; set; }
    }

    /// <summary>
    /// كائن نقل البيانات لإنشاء مرحلة دراسية جديدة
    /// </summary>
    public class CreateGradeDto
    {
        /// <summary>
        /// اسم المرحلة (مطلوب) - مثال: "الصف الأول الابتدائي"
        /// </summary>
        public string GradeName { get; set; }

        /// <summary>
        /// رقم المرحلة (مطلوب) - مثال: 1, 2, 3
        /// </summary>
        public int GradeLevel { get; set; }

        /// <summary>
        /// وصف المرحلة الدراسية (اختياري)
        /// </summary>
        public string Description { get; set; }
    }

    #endregion

    #region Class DTOs

    /// <summary>
    /// كائن نقل البيانات لعرض معلومات الصف الدراسي
    /// </summary>
    public class ClassDto
    {
        /// <summary>
        /// المعرف الفريد للصف
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// اسم الصف (مثال: "Class A", "الصف أ")
        /// </summary>
        public string ClassName { get; set; }

        /// <summary>
        /// معرف المرحلة الدراسية
        /// </summary>
        public long GradeId { get; set; }

        /// <summary>
        /// اسم المرحلة الدراسية
        /// </summary>
        public string GradeName { get; set; }

        /// <summary>
        /// السعة القصوى للصف
        /// </summary>
        public int Capacity { get; set; }

        /// <summary>
        /// عدد الطلاب الحالي في الصف
        /// </summary>
        public int CurrentStudentsCount { get; set; }

        /// <summary>
        /// حالة نشاط الصف
        /// </summary>
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// كائن نقل البيانات لإنشاء صف دراسي جديد
    /// </summary>
    public class CreateClassDto
    {
        /// <summary>
        /// اسم الصف (مطلوب) - مثال: "الصف 1/أ"
        /// </summary>
        public string ClassName { get; set; }

        /// <summary>
        /// معرف المرحلة الدراسية (مطلوب)
        /// </summary>
        public long GradeId { get; set; }

        /// <summary>
        /// السعة القصوى للصف (مطلوب) - مثال: 30
        /// </summary>
        public int Capacity { get; set; }
    }

    #endregion

    #region Subject DTOs

    /// <summary>
    /// كائن نقل البيانات لعرض معلومات المادة الدراسية
    /// </summary>
    public class SubjectDto
    {
        /// <summary>
        /// المعرف الفريد للمادة
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// اسم المادة (مثال: "الرياضيات", "Mathematics")
        /// </summary>
        public string SubjectName { get; set; }

        /// <summary>
        /// كود المادة (مثال: "MATH101")
        /// </summary>
        public string SubjectCode { get; set; }

        /// <summary>
        /// عدد الساعات المعتمدة
        /// </summary>
        public int Credits { get; set; }

        /// <summary>
        /// وصف المادة ومحتواها
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// هل المادة اختيارية؟
        /// </summary>
        public bool IsOptional { get; set; }

        /// <summary>
        /// حالة نشاط المادة
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// تاريخ إنشاء السجل
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// كائن نقل البيانات لإنشاء مادة دراسية جديدة
    /// </summary>
    public class CreateSubjectDto
    {
        /// <summary>
        /// اسم المادة (مطلوب) - مثال: "الرياضيات"
        /// </summary>
        public string SubjectName { get; set; }

        /// <summary>
        /// كود المادة (مطلوب) - مثال: "MATH101"
        /// </summary>
        public string SubjectCode { get; set; }

        /// <summary>
        /// عدد الساعات المعتمدة (مطلوب)
        /// </summary>
        public int Credits { get; set; }

        /// <summary>
        /// وصف المادة ومحتواها (اختياري)
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// هل المادة اختيارية؟ (افتراضي: false)
        /// </summary>
        public bool IsOptional { get; set; } = false;
    }

    /// <summary>
    /// كائن نقل البيانات لتحديث بيانات مادة دراسية
    /// </summary>
    public class UpdateSubjectDto
    {
        /// <summary>
        /// المعرف الفريد للمادة (مطلوب)
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// اسم المادة
        /// </summary>
        public string SubjectName { get; set; }

        /// <summary>
        /// عدد الساعات المعتمدة
        /// </summary>
        public int Credits { get; set; }

        /// <summary>
        /// وصف المادة ومحتواها
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// هل المادة اختيارية؟
        /// </summary>
        public bool IsOptional { get; set; }
    }

    #endregion

    #region Timetable DTOs

    /// <summary>
    /// كائن نقل البيانات لعرض معلومات الجدول الدراسي
    /// </summary>
    public class TimetableDto
    {
        /// <summary>
        /// المعرف الفريد للجدول
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// معرف الشعبة
        /// </summary>
        public long SectionId { get; set; }

        /// <summary>
        /// اسم الشعبة
        /// </summary>
        public string SectionName { get; set; }

        /// <summary>
        /// معرف السنة الدراسية
        /// </summary>
        public long AcademicYearId { get; set; }

        /// <summary>
        /// اسم السنة الدراسية
        /// </summary>
        public string AcademicYearName { get; set; }

        /// <summary>
        /// الفصل الدراسي (الأول، الثاني)
        /// </summary>
        public string Semester { get; set; }

        /// <summary>
        /// تاريخ بداية سريان الجدول
        /// </summary>
        public DateTime EffectiveFrom { get; set; }

        /// <summary>
        /// تاريخ نهاية سريان الجدول
        /// </summary>
        public DateTime? EffectiveTo { get; set; }

        /// <summary>
        /// فترات الجدول (الحصص)
        /// </summary>
        public List<TimetablePeriodDto> Periods { get; set; }
    }

    /// <summary>
    /// كائن نقل البيانات لعرض معلومات فترة الجدول (الحصة)
    /// </summary>
    public class TimetablePeriodDto
    {
        /// <summary>
        /// المعرف الفريد للحصة
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// اليوم (الأحد، الاثنين، الثلاثاء، ...)
        /// </summary>
        public string DayOfWeek { get; set; }

        /// <summary>
        /// رقم الحصة في اليوم (1، 2، 3، ...)
        /// </summary>
        public int PeriodNumber { get; set; }

        /// <summary>
        /// معرف المادة
        /// </summary>
        public long SubjectId { get; set; }

        /// <summary>
        /// اسم المادة
        /// </summary>
        public string SubjectName { get; set; }

        /// <summary>
        /// معرف المعلم
        /// </summary>
        public long TeacherId { get; set; }

        /// <summary>
        /// اسم المعلم
        /// </summary>
        public string TeacherName { get; set; }

        /// <summary>
        /// وقت بداية الحصة
        /// </summary>
        public TimeSpan StartTime { get; set; }

        /// <summary>
        /// وقت نهاية الحصة
        /// </summary>
        public TimeSpan EndTime { get; set; }

        /// <summary>
        /// مدة الحصة بالدقائق
        /// </summary>
        public int Duration { get; set; }

        /// <summary>
        /// نوع الحصة (محاضرة، معمل، تطبيق عملي)
        /// </summary>
        public string PeriodType { get; set; }

        /// <summary>
        /// رقم القاعة/الغرفة
        /// </summary>
        public string RoomNumber { get; set; }
    }

    /// <summary>
    /// كائن نقل البيانات لإنشاء جدول دراسي جديد
    /// </summary>
    public class CreateTimetableDto
    {
        /// <summary>
        /// معرف الشعبة (مطلوب)
        /// </summary>
        public long SectionId { get; set; }

        /// <summary>
        /// معرف السنة الدراسية (مطلوب)
        /// </summary>
        public long AcademicYearId { get; set; }

        /// <summary>
        /// الفصل الدراسي (مطلوب) - مثال: "الفصل الأول"
        /// </summary>
        public string Semester { get; set; }

        /// <summary>
        /// تاريخ بداية سريان الجدول (مطلوب)
        /// </summary>
        public DateTime EffectiveFrom { get; set; }

        /// <summary>
        /// تاريخ نهاية سريان الجدول (اختياري)
        /// </summary>
        public DateTime? EffectiveTo { get; set; }
    }

    /// <summary>
    /// كائن نقل البيانات لإنشاء فترة جدول (حصة) جديدة
    /// </summary>
    public class CreateTimetablePeriodDto
    {
        /// <summary>
        /// معرف الجدول (مطلوب)
        /// </summary>
        public long TimetableId { get; set; }

        /// <summary>
        /// اليوم (مطلوب) - مثال: "الأحد", "الاثنين"
        /// </summary>
        public string DayOfWeek { get; set; }

        /// <summary>
        /// رقم الحصة في اليوم (مطلوب) - مثال: 1, 2, 3
        /// </summary>
        public int PeriodNumber { get; set; }

        /// <summary>
        /// معرف المادة (مطلوب)
        /// </summary>
        public long SubjectId { get; set; }

        /// <summary>
        /// معرف المعلم (مطلوب)
        /// </summary>
        public long TeacherId { get; set; }

        /// <summary>
        /// وقت بداية الحصة (مطلوب) - مثال: 08:00
        /// </summary>
        public TimeSpan StartTime { get; set; }

        /// <summary>
        /// وقت نهاية الحصة (مطلوب) - مثال: 09:00
        /// </summary>
        public TimeSpan EndTime { get; set; }

        /// <summary>
        /// مدة الحصة بالدقائق (مطلوب) - مثال: 45
        /// </summary>
        public int Duration { get; set; }

        /// <summary>
        /// نوع الحصة (اختياري) - مثال: "محاضرة", "معمل"
        /// </summary>
        public string PeriodType { get; set; }

        /// <summary>
        /// رقم القاعة/الغرفة (اختياري) - مثال: "A101"
        /// </summary>
        public string RoomNumber { get; set; }
    }

    #endregion
}
