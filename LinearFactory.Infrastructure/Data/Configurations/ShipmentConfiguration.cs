using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Shipments");
        builder.Property(s => s.TrackingNumber).HasMaxLength(100);
        builder.Property(s => s.Notes).HasMaxLength(500);
        builder.HasOne(s => s.SalesOrder)
            .WithMany(o => o.Shipments)
            .HasForeignKey(s => s.SalesOrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.ShippingAddress)
            .WithMany(a => a.Shipments)
            .HasForeignKey(s => s.ShippingAddressId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
