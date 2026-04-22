using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Students
{
    /// <summary>
    /// كيان ولي الأمر - يرث من PersonBase
    /// يمثل الأب، الأم، أو الوصي القانوني
    /// محدّث لنظام ERP الكامل
    /// </summary>
    public class Parent : PersonBase
    {
        #region Basic Information

        /// <summary>
        /// الاسم الثاني - لاستكمال الاسم الرباعي
        /// </summary>
        /// <summary>
        /// الاسم الثاني - لاستكمال الاسم الرباعي
        /// </summary>
        [MaxLength(100)]
        public string? SecondName { get; set; }

        /// <summary>
        /// الاسم الثالث - لاستكمال الاسم الرباعي
        /// </summary>
        [MaxLength(100)]
        public string? ThirdName { get; set; }

        /// <summary>
        /// اسم العائلة الكامل - الاسم الرابع
        /// </summary>
        [MaxLength(100)]
        public string? FourthName { get; set; }

        /// <summary>
        /// الاسم الكامل الرباعي - خاصية محسوبة
        /// </summary>
        public string FullQuadName => $"{FirstName} {SecondName} {ThirdName} {FourthName}".Trim();

        /// <summary>
        /// العلاقة بالطالب (أب، أم، وصي، جد، إلخ)
        /// </summary>
        /// <summary>
        /// العلاقة بالطالب (أب، أم، وصي، جد، إلخ)
        /// </summary>
        [MaxLength(50)]
        public string? Relationship { get; set; }

        /// <summary>
        /// الرقم الوطني/الهوية
        /// </summary>
        [MaxLength(50)]
        public string NationalId { get; set; }

        #endregion

        #region Employment Information

        /// <summary>
        /// المهنة/الوظيفة
        /// </summary>
        [MaxLength(100)]
        public string? Occupation { get; set; }

        /// <summary>
        /// اسم جهة العمل
        /// </summary>
        [MaxLength(200)]
        public string? EmployerName { get; set; }

        /// <summary>
        /// عنوان جهة العمل
        /// </summary>
        [MaxLength(200)]
        public string? EmployerAddress { get; set; }

        /// <summary>
        /// هاتف العمل
        /// </summary>
        /// <summary>
        /// هاتف العمل
        /// </summary>
        [MaxLength(20)]
        public string? WorkPhone { get; set; }

        /// <summary>
        /// تحويلة هاتف العمل
        /// </summary>
        [MaxLength(20)]
        public string? WorkPhoneExtension { get; set; }

        #endregion

        #region Financial Information

        /// <summary>
        /// الدخل الشهري
        /// </summary>
        public decimal? MonthlyIncome { get; set; }

        /// <summary>
        /// الحالة المالية (ممتاز، جيد، متوسط، ضعيف)
        /// </summary>
        [MaxLength(100)]
        public string? FinancialStatus { get; set; }

        #endregion

        #region File Attachments

        /// <summary>
        /// مسار صورة الهوية الوطنية
        /// </summary>
        [MaxLength(500)]
        public string? NationalIdCopyPath { get; set; }

        /// <summary>
        /// مسار إثبات الدخل (كشف راتب، عقد عمل، إلخ)
        /// </summary>
        [MaxLength(500)]
        public string? ProofOfIncomePath { get; set; }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// الطلاب المرتبطون بولي الأمر
        /// </summary>
        public virtual ICollection<StudentParent> StudentParents { get; set; }

        #endregion
    }
}
