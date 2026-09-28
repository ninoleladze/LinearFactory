using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class MaintenanceRecordConfiguration : IEntityTypeConfiguration<MaintenanceRecord>
{
    public void Configure(EntityTypeBuilder<MaintenanceRecord> builder)
    {
        builder.ToTable("MaintenanceRecords");
        builder.Property(r => r.Type).IsRequired().HasMaxLength(50);
        builder.Property(r => r.Description).HasMaxLength(1000);
        builder.Property(r => r.Cost).HasColumnType("decimal(18,2)");
        builder.HasOne(r => r.Machine)
            .WithMany(m => m.MaintenanceRecords)
            .HasForeignKey(r => r.MachineId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.PerformedBy)
            .WithMany(e => e.MaintenanceRecords)
            .HasForeignKey(r => r.PerformedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
