using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Security;

namespace Smart_School_Managment_System.Infrastructure.Configurations
{
    /// <summary>
    /// إعدادات كيان RefreshToken
    /// Fix: جعل الحقول ReplacedByToken و ReasonRevoked و RevokedByIp اختيارية
    /// </summary>
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            // جعل الحقول اختيارية في قاعدة البيانات (Nullable)
            builder.Property(rt => rt.ReplacedByToken)
                .IsRequired(false);

            builder.Property(rt => rt.ReasonRevoked)
                .IsRequired(false);

            builder.Property(rt => rt.RevokedByIp)
                .IsRequired(false);
        }
    }
}
