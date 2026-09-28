using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class MachineTelemetryConfiguration : IEntityTypeConfiguration<MachineTelemetry>
{
    public void Configure(EntityTypeBuilder<MachineTelemetry> builder)
    {
        builder.ToTable("MachineTelemetries");
        builder.HasOne(t => t.Machine)
            .WithMany(m => m.Telemetries)
            .HasForeignKey(t => t.MachineId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
