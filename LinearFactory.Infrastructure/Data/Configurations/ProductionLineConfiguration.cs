using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class ProductionLineConfiguration : IEntityTypeConfiguration<ProductionLine>
{
    public void Configure(EntityTypeBuilder<ProductionLine> builder)
    {
        builder.ToTable("ProductionLines");
        builder.Property(l => l.Name).IsRequired().HasMaxLength(100);
        builder.Property(l => l.Location).HasMaxLength(200);
    }
}
