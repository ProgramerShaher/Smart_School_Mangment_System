using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Notifications;

namespace Smart_School_Managment_System.Infrastucture.Configurations.Communication
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Smart_School_Managment_System.Core.Entities.Notifications.Notification>
    {
        public void Configure(EntityTypeBuilder<Smart_School_Managment_System.Core.Entities.Notifications.Notification> builder)
        {
            builder.ToTable("Notifications");

            builder.Property(n => n.Title).IsRequired().HasMaxLength(200);
            builder.Property(n => n.Message).IsRequired();
            builder.Property(n => n.NotificationType).HasMaxLength(50);

            // Relationships
            builder.HasOne(n => n.SentByUser)
                .WithMany(u => u.SentNotifications)
                .HasForeignKey(n => n.SentBy)
                .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
