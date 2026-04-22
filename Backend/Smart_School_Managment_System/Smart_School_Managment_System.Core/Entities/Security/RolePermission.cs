using System;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Security
{
    /// <summary>
    /// كيان ربط الدور بالصلاحية - Many-to-Many Join Table
    /// يربط Role مع Permission لتحديد الصلاحيات المتاحة لكل دور
    /// </summary>
    public class RolePermission : EntityBase
    {
        /// <summary>
        /// معرف الدور - Foreign Key
        /// </summary>
        [Required]
        public long RoleId { get; set; }

        /// <summary>
        /// معرف الصلاحية - Foreign Key
        /// </summary>
        [Required]
        public long PermissionId { get; set; }

        /// <summary>
        /// تاريخ منح الصلاحية للدور
        /// </summary>
        [Required]
        public DateTime GrantedDate { get; set; } = DateTime.UtcNow;

        // Navigation Properties

        /// <summary>
        /// الدور المرتبط
        /// </summary>
        public virtual Role Role { get; set; }

        /// <summary>
        /// الصلاحية المرتبطة
        /// </summary>
        public virtual Permission Permission { get; set; }
    }
}
