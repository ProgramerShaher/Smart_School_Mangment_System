namespace Smart_School_Managment_System.Core.Enums
{
    /// <summary>
    /// حالة التسجيل الدراسي
    /// </summary>
    // public enum EnrollmentStatus
    // {
    //     /// <summary>
    //     /// نشط
    //     /// </summary>
    //     Active = 1,

    //     /// <summary>
    //     /// منقول
    //     /// </summary>
    //     Transferred = 2,

    //     /// <summary>
    //     /// متخرج
    //     /// </summary>
    //     Graduated = 3,

    //     /// <summary>
    //     /// منسحب
    //     /// </summary>
    //     Dropped = 4
    // }

    /// <summary>
    /// حالة الحضور
    /// </summary>
    public enum AttendanceStatus
    {
        /// <summary>
        /// حاضر
        /// </summary>
        Present = 1,

        /// <summary>
        /// غائب
        /// </summary>
        Absent = 2,

        /// <summary>
        /// متأخر
        /// </summary>
        Late = 3,

        /// <summary>
        /// غياب بعذر
        /// </summary>
        Excused = 4
    }

    /// <summary>
    /// نوع الامتحان
    /// </summary>
    public enum ExamType
    {
        /// <summary>
        /// اختبار قصير
        /// </summary>
        Quiz = 1,

        /// <summary>
        /// شهري
        /// </summary>
        Monthly = 2,

        /// <summary>
        /// نصف سنوي
        /// </summary>
        Midterm = 3,

        /// <summary>
        /// نهائي
        /// </summary>
        Final = 4
    }

    /// <summary>
    /// حالة الدفع
    /// </summary>
    public enum PaymentStatus
    {
        /// <summary>
        /// معلق
        /// </summary>
        Pending = 1,

        /// <summary>
        /// جزئي
        /// </summary>
        Partial = 2,

        /// <summary>
        /// مدفوع
        /// </summary>
        Paid = 3,

        /// <summary>
        /// متأخر
        /// </summary>
        Overdue = 4
    }

    /// <summary>
    /// طريقة الدفع
    /// </summary>
    public enum PaymentMethod
    {
        /// <summary>
        /// نقدي
        /// </summary>
        Cash = 1,

        /// <summary>
        /// بطاقة
        /// </summary>
        Card = 2,

        /// <summary>
        /// تحويل بنكي
        /// </summary>
        BankTransfer = 3,

        /// <summary>
        /// شيك
        /// </summary>
        Cheque = 4
    }

    /// <summary>
    /// نوع الإشعار
    /// </summary>
    public enum NotificationType
    {
        /// <summary>
        /// معلومة
        /// </summary>
        Info = 1,

        /// <summary>
        /// تحذير
        /// </summary>
        Warning = 2,

        /// <summary>
        /// تنبيه
        /// </summary>
        Alert = 3,

        /// <summary>
        /// إعلان
        /// </summary>
        Announcement = 4
    }

    /// <summary>
    /// الأولوية
    /// </summary>
    public enum Priority
    {
        /// <summary>
        /// منخفض
        /// </summary>
        Low = 1,

        /// <summary>
        /// متوسط
        /// </summary>
        Medium = 2,

        /// <summary>
        /// عالي
        /// </summary>
        High = 3,

        /// <summary>
        /// عاجل
        /// </summary>
        Urgent = 4
    }

    /// <summary>
    /// الجنس
    /// </summary>
    public enum Gender
    {
        /// <summary>
        /// ذكر
        /// </summary>
        Male = 1,

        /// <summary>
        /// أنثى
        /// </summary>
        Female = 2
    }
}
