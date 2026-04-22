using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Smart_School_Managment_System.Core.Entities.Students;

namespace Smart_School_Managment_System.Core.Entities.Academic
{
	/// <summary>
	/// كيان المسار الدراسي (Stream)
	/// مثال: علمي، أدبي
	/// </summary>
	public class Stream : EntityBase
	{
		/// <summary>
		/// اسم المسار (علمي / أدبي)
		/// </summary>
		[Required]
		[MaxLength(100)]
		public string StreamName { get; set; }

		/// <summary>
		/// كود المسار (اختياري للتسهيل في النظام)
		/// مثال: SCI, LIT
		/// </summary>
		[MaxLength(20)]
		public string StreamCode { get; set; }

		/// <summary>
		/// وصف المسار
		/// </summary>
		[MaxLength(500)]
		public string Description { get; set; }

		/// <summary>
		/// معرف المرحلة الدراسية (Grade)
		/// المسار يتبع صف معين
		/// </summary>
		[Required]
		public long GradeId { get; set; }

		/// <summary>
		/// هل المسار فعال؟
		/// </summary>
		public bool IsActive { get; set; } = true;

		// Navigation Properties

		/// <summary>
		/// المرحلة الدراسية التابعة له
		/// </summary>
		public virtual Grade Grade { get; set; }

		/// <summary>
		/// الشعب التابعة لهذا المسار
		/// </summary>
		public virtual ICollection<Section> Sections { get; set; }

		/// <summary>
		/// تسجيلات الطلاب في هذا المسار
		/// </summary>
		public virtual ICollection<Enrollment> Enrollments { get; set; }
	}
}