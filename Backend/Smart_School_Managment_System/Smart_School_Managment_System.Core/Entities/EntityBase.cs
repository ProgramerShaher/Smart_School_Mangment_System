using System;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities
{
    /// <summary>
    /// الكيان الأساسي لجميع الكيانات في النظام
    /// يحتوي على الحقول المشتركة للتدقيق والتتبع
    /// Audit Trail, Soft Delete, Optimistic Concurrency
    /// </summary>
    public abstract class EntityBase
    {
        /// <summary>
        /// المعرف الفريد للكيان - Primary Key
        /// </summary>
        [Key]
        public long Id { get; set; }

        /// <summary>
        /// تاريخ ووقت إنشاء السجل
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// معرف المستخدم الذي أنشأ السجل
        /// </summary>
        public long? CreatedBy { get; set; }

        /// <summary>
        /// تاريخ ووقت آخر تعديل للسجل
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// معرف المستخدم الذي عدّل السجل آخر مرة
        /// </summary>
        public long? UpdatedBy { get; set; }

        /// <summary>
        /// حالة نشاط السجل - يستخدم لتفعيل/تعطيل السجل
        /// </summary>
        [Required]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// علامة الحذف المنطقي - Soft Delete
        /// السجل لا يُحذف فعلياً من قاعدة البيانات
        /// </summary>
        [Required]
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// رمز الإصدار للتحكم في التزامن المتفائل
        /// Optimistic Concurrency Token
        /// يمنع التعارضات عند التعديل المتزامن
        /// </summary>
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
