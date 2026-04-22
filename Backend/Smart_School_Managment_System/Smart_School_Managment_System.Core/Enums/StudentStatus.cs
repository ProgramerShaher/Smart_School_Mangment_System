namespace Smart_School_Managment_System.Core.Enums
{
    /// <summary>
    /// حالة الطالب في النظام
    /// Student Status in the System
    /// </summary>
    public enum StudentStatus
    {
        /// <summary>
        /// قيد المراجعة - في انتظار الموافقة
        /// Pending - Awaiting Approval
        /// </summary>
        Pending = 0,

        /// <summary>
        /// نشط - مسجل ويدرس حالياً
        /// Active - Currently Enrolled and Studying
        /// </summary>
        Active = 1,

        /// <summary>
        /// موقوف - تم إيقافه مؤقتاً
        /// Suspended - Temporarily Suspended
        /// </summary>
        Suspended = 2,

        /// <summary>
        /// منقول - تم نقله لمدرسة أخرى
        /// Transferred - Transferred to Another School
        /// </summary>
        Transferred = 3,

        /// <summary>
        /// متخرج - أنهى الدراسة بنجاح
        /// Graduated - Successfully Completed Studies
        /// </summary>
        Graduated = 4,

        /// <summary>
        /// منسحب - انسحب من المدرسة
        /// Withdrawn - Withdrawn from School
        /// </summary>
        Withdrawn = 5
    }
}
