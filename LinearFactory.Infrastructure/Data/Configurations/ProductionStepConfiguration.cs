using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class ProductionStepConfiguration : IEntityTypeConfiguration<ProductionStep>
{
    public void Configure(EntityTypeBuilder<ProductionStep> builder)
    {
        builder.ToTable("ProductionSteps");
        builder.Property(s => s.Description).IsRequired().HasMaxLength(500);
        builder.HasOne(s => s.ProductionOrder)
            .WithMany(o => o.Steps)
            .HasForeignKey(s => s.ProductionOrderId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(s => s.Machine)
            .WithMany(m => m.ProductionSteps)
            .HasForeignKey(s => s.MachineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
