using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Transportation;

namespace Smart_School_Managment_System.Infrastucture.Configurations.Transportation
{
    public class TransportSubscriptionConfiguration : IEntityTypeConfiguration<TransportSubscription>
    {
        public void Configure(EntityTypeBuilder<TransportSubscription> builder)
        {
            builder.ToTable("TransportSubscriptions");

            builder.Property(s => s.PickupLocation).HasMaxLength(200);
            builder.Property(s => s.DropOffLocation).HasMaxLength(200);

            // Relationships - Using Restrict to prevent logical issues
            
            builder.HasOne(s => s.Student)
                .WithMany(st => st.TransportSubscriptions)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Bus)
                .WithMany(b => b.TransportSubscriptions)
                .HasForeignKey(s => s.BusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Route)
                .WithMany(r => r.TransportSubscriptions)
                .HasForeignKey(s => s.RouteId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
