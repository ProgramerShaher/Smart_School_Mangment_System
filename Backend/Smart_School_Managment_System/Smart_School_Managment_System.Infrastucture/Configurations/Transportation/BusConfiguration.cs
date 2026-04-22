using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Transportation;

namespace Smart_School_Managment_System.Infrastucture.Configurations.Transportation
{
    public class BusConfiguration : IEntityTypeConfiguration<Bus>
    {
        public void Configure(EntityTypeBuilder<Bus> builder)
        {
            builder.ToTable("Buses");

            builder.Property(b => b.BusNumber).IsRequired().HasMaxLength(20);
            builder.Property(b => b.PlateNumber).IsRequired().HasMaxLength(20);
            builder.Property(b => b.DriverName).IsRequired().HasMaxLength(100);
            builder.Property(b => b.DriverContact).HasMaxLength(20);
            builder.Property(b => b.Status).HasMaxLength(50).HasDefaultValue("Active");

            // Indexes for faster lookup
            builder.HasIndex(b => b.BusNumber).IsUnique();
            builder.HasIndex(b => b.PlateNumber);
        }
    }
}
