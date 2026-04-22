namespace Smart_School_Managment_System.Core.Enums
{
    /// <summary>
    /// حالة تسجيل الطالب في السنة الدراسية
    /// Enrollment Status in Academic Year
    /// </summary>
    public enum EnrollmentStatus
    {
        /// <summary>
        /// قيد المراجعة - تم تقديم طلب التسجيل ولم يتم اعتماده بعد
        /// Pending - Enrollment request submitted but not yet approved
        /// </summary>
        Pending = 0,

        /// <summary>
        /// نشط - الطالب مسجل ويدرس حالياً
        /// Active - Student is currently enrolled and studying
        /// </summary>
        Active = 1,

        /// <summary>
        /// موقوف - تم إيقاف التسجيل مؤقتاً
        /// Suspended - Enrollment temporarily suspended
        /// </summary>
        Suspended = 2,

        /// <summary>
        /// تمت الترقية - تم ترقية الطالب للسنة/الصف التالي
        /// Promoted - Student has been promoted to next grade/year
        /// </summary>
        Promoted = 3,

        /// <summary>
        /// منقول - تم نقل الطالب لشعبة أخرى
        /// Transferred - Student transferred to another section
        /// </summary>
        Transferred = 4,

        /// <summary>
        /// مكتمل - أنهى السنة الدراسية بنجاح
        /// Completed - Successfully completed the academic year
        /// </summary>
        Completed = 5,

        /// <summary>
        /// ملغي - تم إلغاء التسجيل
        /// Cancelled - Enrollment was cancelled
        /// </summary>
        Cancelled = 6
    }

}
