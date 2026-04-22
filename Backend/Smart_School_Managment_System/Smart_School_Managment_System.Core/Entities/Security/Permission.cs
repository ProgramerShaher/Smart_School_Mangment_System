using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Security
{
    /// <summary>
    /// كيان الصلاحية - يحدد العمليات المسموح بها في النظام
    /// يستخدم في Permission-Based Authorization
    /// مثال: "Student.Create", "Teacher.Delete", "Report.View"
    /// </summary>
    public class Permission : EntityBase
    {
        /// <summary>
        /// اسم الصلاحية - فريد في النظام
        /// مثال: "Student.Create", "Student.Read", "Student.Update", "Student.Delete"
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        /// <summary>
        /// الاسم المعياري للصلاحية (بأحرف كبيرة) - للبحث السريع
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string NormalizedName { get; set; }

        /// <summary>
        /// وصف الصلاحية وما تسمح به
        /// مثال: "السماح بإنشاء طالب جديد"
        /// </summary>
        [MaxLength(500)]
        public string Description { get; set; }

        /// <summary>
        /// الوحدة/القسم الذي تنتمي إليه الصلاحية
        /// مثال: "Students", "Teachers", "Reports", "Settings"
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Module { get; set; }

        // Navigation Properties

        /// <summary>
        /// الأدوار التي تمتلك هذه الصلاحية
        /// علاقة Many-to-Many مع Role عبر RolePermission
        /// </summary>
        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }
}
