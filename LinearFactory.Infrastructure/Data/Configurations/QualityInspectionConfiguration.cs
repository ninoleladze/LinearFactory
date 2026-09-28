using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class QualityInspectionConfiguration : IEntityTypeConfiguration<QualityInspection>
{
    public void Configure(EntityTypeBuilder<QualityInspection> builder)
    {
        builder.ToTable("QualityInspections");
        builder.Property(q => q.Notes).HasMaxLength(1000);
        builder.HasOne(q => q.ProductionOrder)
            .WithMany(o => o.Inspections)
            .HasForeignKey(q => q.ProductionOrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(q => q.Inspector)
            .WithMany()
            .HasForeignKey(q => q.InspectorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
