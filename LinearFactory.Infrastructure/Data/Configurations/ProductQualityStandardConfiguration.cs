using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class ProductQualityStandardConfiguration : IEntityTypeConfiguration<ProductQualityStandard>
{
    public void Configure(EntityTypeBuilder<ProductQualityStandard> builder)
    {
        builder.ToTable("ProductQualityStandards");
        builder.HasKey(pqs => new { pqs.ProductId, pqs.QualityStandardId });
        builder.Property(pqs => pqs.MinThreshold).HasColumnType("decimal(18,4)");
        builder.Property(pqs => pqs.MaxThreshold).HasColumnType("decimal(18,4)");
        builder.HasOne(pqs => pqs.Product)
            .WithMany(p => p.ProductQualityStandards)
            .HasForeignKey(pqs => pqs.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(pqs => pqs.QualityStandard)
            .WithMany(q => q.ProductQualityStandards)
            .HasForeignKey(pqs => pqs.QualityStandardId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
