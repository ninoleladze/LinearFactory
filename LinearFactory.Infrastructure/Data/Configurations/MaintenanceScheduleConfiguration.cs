using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class MaintenanceScheduleConfiguration : IEntityTypeConfiguration<MaintenanceSchedule>
{
    public void Configure(EntityTypeBuilder<MaintenanceSchedule> builder)
    {
        builder.ToTable("MaintenanceSchedules");
        builder.HasIndex(s => s.MachineId).IsUnique();
        builder.HasOne(s => s.Machine)
            .WithOne(m => m.MaintenanceSchedule)
            .HasForeignKey<MaintenanceSchedule>(s => s.MachineId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
