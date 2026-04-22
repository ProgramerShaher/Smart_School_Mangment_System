namespace Smart_School_Managment_System.Core.Enums
{
    /// <summary>
    /// حالة الاستعارة
    /// Loan Status
    /// </summary>
    public enum LoanStatus
    {
        /// <summary>
        /// نشط - الكتاب مستعار حالياً
        /// Active - Book is currently borrowed
        /// </summary>
        Active = 1,

        /// <summary>
        /// تم الإرجاع - الكتاب تم إرجاعه
        /// Returned - Book has been returned
        /// </summary>
        Returned = 2,

        /// <summary>
        /// متأخر - تجاوز موعد الإرجاع
        /// Overdue - Past due date
        /// </summary>
        Overdue = 3,

        /// <summary>
        /// مفقود - الكتاب مفقود
        /// Lost - Book is lost
        /// </summary>
        Lost = 4,

        /// <summary>
        /// تالف - الكتاب تالف
        /// Damaged - Book is damaged
        /// </summary>
        Damaged = 5
    }

    /// <summary>
    /// حالة نسخة الكتاب
    /// Book Copy Condition
    /// </summary>
    public enum BookCondition
    {
        /// <summary>
        /// جديد
        /// New
        /// </summary>
        New = 1,

        /// <summary>
        /// جيد جداً
        /// Excellent
        /// </summary>
        Excellent = 2,

        /// <summary>
        /// جيد
        /// Good
        /// </summary>
        Good = 3,

        /// <summary>
        /// مقبول
        /// Fair
        /// </summary>
        Fair = 4,

        /// <summary>
        /// سيء
        /// Poor
        /// </summary>
        Poor = 5,

        /// <summary>
        /// تالف
        /// Damaged
        /// </summary>
        Damaged = 6
    }

    /// <summary>
    /// حالة الباص
    /// Bus Condition
    /// </summary>
    public enum BusCondition
    {
        /// <summary>
        /// ممتاز
        /// Excellent
        /// </summary>
        Excellent = 1,

        /// <summary>
        /// جيد
        /// Good
        /// </summary>
        Good = 2,

        /// <summary>
        /// يحتاج صيانة
        /// Needs Maintenance
        /// </summary>
        NeedsMaintenance = 3,

        /// <summary>
        /// خارج الخدمة
        /// Out of Service
        /// </summary>
        OutOfService = 4
    }

    /// <summary>
    /// حالة تشغيل الباص
    /// Bus Status
    /// </summary>
    public enum BusStatus
    {
        /// <summary>
        /// نشط
        /// Active
        /// </summary>
        Active = 1,

        /// <summary>
        /// غير نشط
        /// Inactive
        /// </summary>
        Inactive = 2,

        /// <summary>
        /// تحت الصيانة
        /// Under Maintenance
        /// </summary>
        UnderMaintenance = 3
    }

    /// <summary>
    /// حالة اشتراك النقل
    /// Transport Subscription Status
    /// </summary>
    public enum SubscriptionStatus
    {
        /// <summary>
        /// نشط
        /// Active
        /// </summary>
        Active = 1,

        /// <summary>
        /// موقوف
        /// Suspended
        /// </summary>
        Suspended = 2,

        /// <summary>
        /// ملغي
        /// Cancelled
        /// </summary>
        Cancelled = 3,

        /// <summary>
        /// منتهي
        /// Expired
        /// </summary>
        Expired = 4
    }
}
