using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class MachineConfiguration : IEntityTypeConfiguration<Machine>
{
    public void Configure(EntityTypeBuilder<Machine> builder)
    {
        builder.ToTable("Machines");
        builder.Property(m => m.Name).IsRequired().HasMaxLength(100);
        builder.Property(m => m.SerialNumber).IsRequired().HasMaxLength(50);
        builder.HasIndex(m => m.SerialNumber).IsUnique();
        builder.HasOne(m => m.MachineType)
            .WithMany(t => t.Machines)
            .HasForeignKey(m => m.MachineTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(m => m.ProductionLine)
            .WithMany(l => l.Machines)
            .HasForeignKey(m => m.ProductionLineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
