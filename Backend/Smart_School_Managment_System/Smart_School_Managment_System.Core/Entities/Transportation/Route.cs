using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Smart_School_Managment_System.Core.Entities.Transportation
{
    /// <summary>
    /// كيان المسار - يمثل خط سير للحافلات
    /// </summary>
    public class Route : EntityBase
    {
        /// <summary>
        /// اسم المسار (مثلاً: خط الشمال، حي الزهور)
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string RouteName { get; set; }

        /// <summary>
        /// موقع البداية
        /// Start Location
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string StartLocation { get; set; }

        /// <summary>
        /// موقع النهاية
        /// End Location
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string EndLocation { get; set; }

        // Navigation Properties

        /// <summary>
        /// اشتراكات النقل المرتبطة بهذا المسار
        /// </summary>
        public virtual ICollection<TransportSubscription> TransportSubscriptions { get; set; }
    }
}
