using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Security
{
    /// <summary>
    /// كيان الدور - يحدد مجموعة من الصلاحيات في النظام
    /// مثال: Admin, Teacher, Student, Parent
    /// </summary>
    public class Role : EntityBase
    {
        /// <summary>
        /// اسم الدور (مثل: Admin, Teacher, Student, Parent)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        /// <summary>
        /// الاسم المعياري للدور (بأحرف كبيرة) - للبحث السريع
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string NormalizedName { get; set; }

        /// <summary>
        /// وصف الدور ومسؤولياته
        /// </summary>
        [MaxLength(500)]
        public string Description { get; set; }

        // Navigation Properties

        /// <summary>
        /// المستخدمون المعينون لهذا الدور
        /// </summary>
        public virtual ICollection<UserRole> UserRoles { get; set; }

        /// <summary>
        /// الصلاحيات المخصصة لهذا الدور
        /// علاقة Many-to-Many مع Permission عبر RolePermission
        /// </summary>
        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }
}
