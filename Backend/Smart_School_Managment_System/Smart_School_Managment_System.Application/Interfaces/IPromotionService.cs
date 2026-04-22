using Smart_School_Managment_System.Application.DTOs.Students;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Smart_School_Managment_System.Application.Interfaces
{
    /// <summary>
    /// واجهة خدمة ترقية الطلاب
    /// Student Promotion Service Interface
    /// </summary>
    public interface IPromotionService
    {
        /// <summary>
        /// ترقية طالب واحد للسنة/الصف التالي
        /// Promote a single student to next grade/year
        /// </summary>
        /// <param name="studentId">معرف الطالب</param>
        /// <param name="targetSectionId">معرف الشعبة المستهدفة</param>
        /// <param name="targetAcademicYearId">معرف السنة الدراسية المستهدفة</param>
        /// <param name="notes">ملاحظات الترقية</param>
        /// <returns>التسجيل الجديد</returns>
        Task<EnrollmentDto> PromoteStudentAsync(
            int studentId,
            int targetSectionId,
            int targetAcademicYearId,
            string? notes = null);

        /// <summary>
        /// ترقية جماعية لجميع طلاب شعبة معينة
        /// Bulk promote all students in a section
        /// </summary>
        /// <param name="sourceSectionId">معرف الشعبة المصدر</param>
        /// <param name="targetGradeId">معرف الصف المستهدف</param>
        /// <param name="targetAcademicYearId">معرف السنة الدراسية المستهدفة</param>
        /// <returns>قائمة التسجيلات الجديدة</returns>
        Task<List<EnrollmentDto>> PromoteSectionAsync(
            int sourceSectionId,
            int targetGradeId,
            int targetAcademicYearId);

        /// <summary>
        /// نقل طالب من شعبة لأخرى في نفس السنة
        /// Transfer student to another section in same year
        /// </summary>
        /// <param name="studentId">معرف الطالب</param>
        /// <param name="targetSectionId">معرف الشعبة المستهدفة</param>
        /// <param name="notes">سبب النقل</param>
        /// <returns>التسجيل الجديد</returns>
        Task<EnrollmentDto> TransferStudentAsync(
            int studentId,
            int targetSectionId,
            string? notes = null);
    }
}
