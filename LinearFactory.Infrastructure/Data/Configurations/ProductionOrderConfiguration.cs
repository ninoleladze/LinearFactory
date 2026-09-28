using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class ProductionOrderConfiguration : IEntityTypeConfiguration<ProductionOrder>
{
    public void Configure(EntityTypeBuilder<ProductionOrder> builder)
    {
        builder.ToTable("ProductionOrders");
        builder.HasOne(o => o.Product)
            .WithMany()
            .HasForeignKey(o => o.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(o => o.AssignedEmployee)
            .WithMany(e => e.ProductionOrders)
            .HasForeignKey(o => o.AssignedEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(o => o.ProductionLine)
            .WithMany(l => l.ProductionOrders)
            .HasForeignKey(o => o.ProductionLineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
