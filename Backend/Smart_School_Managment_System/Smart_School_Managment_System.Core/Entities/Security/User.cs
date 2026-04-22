using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Notifications;

namespace Smart_School_Managment_System.Core.Entities.Security
{
    /// <summary>
    /// كيان المستخدم - يحتوي على بيانات تسجيل الدخول والأمان
    /// محسّن بميزات أمنية متقدمة: PasswordSalt, RefreshToken, Account Locking
    /// </summary>
    public class User : EntityBase
    {
        /// <summary>
        /// اسم المستخدم - فريد في النظام
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        /// <summary>
        /// الاسم المعياري لاسم المستخدم (بأحرف كبيرة) - للبحث السريع
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string NormalizedUsername { get; set; }

        /// <summary>
        /// كلمة المرور المشفرة (Hashed) - Base64 String
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string PasswordHash { get; set; }

        /// <summary>
        /// ملح كلمة المرور (Salt) - Base64 String
        /// لحماية إضافية ضد Rainbow Table Attacks
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string PasswordSalt { get; set; }

        /// <summary>
        /// البريد الإلكتروني - فريد في النظام
        /// </summary>
        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// البريد الإلكتروني المعياري (بأحرف كبيرة) - للبحث السريع
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string NormalizedEmail { get; set; }

        /// <summary>
        /// رقم الهاتف
        /// </summary>
        [MaxLength(20)]
        public string Phone { get; set; }

        /// <summary>
        /// تاريخ آخر تسجيل دخول ناجح
        /// </summary>
        public DateTime? LastLogin { get; set; }

        /// <summary>
        /// حالة قفل الحساب - لمنع الوصول المشبوه
        /// </summary>
        public bool IsLocked { get; set; } = false;

        /// <summary>
        /// تاريخ قفل الحساب (إن وُجد)
        /// </summary>
        public DateTime? LockoutEnd { get; set; }

        /// <summary>
        /// عدد محاولات تسجيل الدخول الفاشلة - لمنع Brute Force Attacks
        /// يتم إعادة تعيينه إلى 0 عند تسجيل دخول ناجح
        /// </summary>
        public int FailedLoginAttempts { get; set; } = 0;

        // Navigation Properties

        /// <summary>
        /// أدوار المستخدم - علاقة Many-to-Many مع Role
        /// </summary>
        public virtual ICollection<UserRole> UserRoles { get; set; }

        /// <summary>
        /// رموز التحديث (Refresh Tokens) الخاصة بالمستخدم
        /// </summary>
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; }

        /// <summary>
        /// الإشعارات المرسلة من هذا المستخدم
        /// </summary>
        public virtual ICollection<Notification> SentNotifications { get; set; }

        /// <summary>
        /// الإشعارات المستلمة لهذا المستخدم
        /// </summary>
        public virtual ICollection<NotificationRecipient> ReceivedNotifications { get; set; }
    }
}
