using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class BomItemConfiguration : IEntityTypeConfiguration<BomItem>
{
    public void Configure(EntityTypeBuilder<BomItem> builder)
    {
        builder.ToTable("BomItems");
        builder.Property(b => b.Quantity).HasColumnType("decimal(18,4)");
        builder.Property(b => b.UnitOfMeasure).IsRequired().HasMaxLength(20);
        builder.HasOne(b => b.ParentProduct)
            .WithMany(p => p.BomItems)
            .HasForeignKey(b => b.ParentProductId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.ChildProduct)
            .WithMany()
            .HasForeignKey(b => b.ChildProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
