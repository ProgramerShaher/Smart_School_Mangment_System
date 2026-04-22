using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_School_Managment_System.Core.Entities.HR;

namespace Smart_School_Managment_System.Infrastucture.Configurations.HR
{
    public class LeaveConfiguration : IEntityTypeConfiguration<Leave>
    {
        public void Configure(EntityTypeBuilder<Leave> builder)
        {
            builder.ToTable("Leaves");

            builder.Property(l => l.LeaveType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(l => l.Reason)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(l => l.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(l => l.ApprovalNotes)
                .HasMaxLength(500);

            // Index
            builder.HasIndex(l => l.EmployeeId);
            builder.HasIndex(l => l.Status);

            // Relationship
            builder.HasOne(l => l.Employee)
                .WithMany(e => e.Leaves)
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
