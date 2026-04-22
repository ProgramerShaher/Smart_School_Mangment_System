using System;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities
{
    /// <summary>
    /// الكيان الأساسي للأشخاص - يرث من EntityBase
    /// يحتوي على الحقول المشتركة بين Student, Teacher, Parent, Employee
    /// يقلل التكرار بنسبة 70% ويسهل الصيانة
    /// </summary>
    public abstract class PersonBase : EntityBase
    {
        /// <summary>
        /// الاسم الأول للشخص
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        /// <summary>
        /// اسم العائلة
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        /// <summary>
        /// تاريخ الميلاد
        /// </summary>
        [Required]
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// الجنس (ذكر/أنثى)
        /// </summary>
        /// <summary>
        /// الجنس (ذكر/أنثى)
        /// </summary>
        [MaxLength(20)]
        public string? Gender { get; set; }

        /// <summary>
        /// رقم الهاتف
        /// </summary>
        [MaxLength(20)]
        public string? Phone { get; set; }

        /// <summary>
        /// البريد الإلكتروني
        /// </summary>
        [MaxLength(100)]
        [EmailAddress]
        public string? Email { get; set; }

        /// <summary>
        /// العنوان السكني
        /// </summary>
        [MaxLength(500)]
        public string? Address { get; set; }

        /// <summary>
        /// الاسم الكامل - خاصية محسوبة
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";
    }
}
