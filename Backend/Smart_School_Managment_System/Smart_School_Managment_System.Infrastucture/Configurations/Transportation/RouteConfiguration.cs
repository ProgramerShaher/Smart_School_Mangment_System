using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.Transportation;

namespace Smart_School_Managment_System.Infrastucture.Configurations.Transportation
{
    public class RouteConfiguration : IEntityTypeConfiguration<Route>
    {
        public void Configure(EntityTypeBuilder<Route> builder)
        {
            builder.ToTable("Routes");

            builder.Property(r => r.RouteName).IsRequired().HasMaxLength(100);
            //builder.Property(r => r.StartPoint).IsRequired().HasMaxLength(200);
            //builder.Property(r => r.EndPoint).IsRequired().HasMaxLength(200);
            //builder.Property(r => r.CostPerTerm).HasColumnType("decimal(18,2)");

            builder.HasIndex(r => r.RouteName);
        }
    }
}
