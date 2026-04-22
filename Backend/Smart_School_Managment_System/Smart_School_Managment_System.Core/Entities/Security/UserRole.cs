using System;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Security
{
    /// <summary>
    /// كيان ربط المستخدم بالدور - Many-to-Many Join Table
    /// يربط User مع Role
    /// </summary>
    public class UserRole : EntityBase
    {
        /// <summary>
        /// معرف المستخدم - Foreign Key
        /// </summary>
        [Required]
        public long UserId { get; set; }

        /// <summary>
        /// معرف الدور - Foreign Key
        /// </summary>
        [Required]
        public long RoleId { get; set; }

        /// <summary>
        /// تاريخ تعيين الدور للمستخدم
        /// </summary>
        [Required]
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

        // Navigation Properties

        /// <summary>
        /// المستخدم المرتبط
        /// </summary>
        public virtual User User { get; set; }

        /// <summary>
        /// الدور المرتبط
        /// </summary>
        public virtual Role Role { get; set; }
    }
}
