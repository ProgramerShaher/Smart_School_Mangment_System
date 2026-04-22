using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Students;

namespace Smart_School_Managment_System.Infrastructure.Configurations
{
    /// <summary>
    /// إعدادات كيان ولي الأمر (Parent)
    /// </summary>
    public class ParentConfiguration : IEntityTypeConfiguration<Parent>
    {
        public void Configure(EntityTypeBuilder<Parent> builder)
        {
            // Indexes لتحسين أداء البحث
            builder.HasIndex(p => p.NationalId).IsUnique(); // الرقم الوطني يجب أن يكون فريداً
            builder.HasIndex(p => p.Email).IsUnique();      // البريد الإلكتروني فريد (موروث من PersonBase)
            builder.HasIndex(p => p.Phone);                 // فهرس للبحث برقم الهاتف

            // Relationships العلاقات
            builder.HasMany(p => p.StudentParents)
                .WithOne(sp => sp.Parent)
                .HasForeignKey(sp => sp.ParentId)
                .OnDelete(DeleteBehavior.Restrict); // منع الحذف التلقائي للحفاظ على البيانات
        }
    }
}
