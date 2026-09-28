using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class QualityStandardConfiguration : IEntityTypeConfiguration<QualityStandard>
{
    public void Configure(EntityTypeBuilder<QualityStandard> builder)
    {
        builder.ToTable("QualityStandards");
        builder.Property(q => q.Name).IsRequired().HasMaxLength(150);
        builder.Property(q => q.Code).IsRequired().HasMaxLength(30);
        builder.HasIndex(q => q.Code).IsUnique();
        builder.Property(q => q.Description).HasMaxLength(500);
        builder.Property(q => q.Category).HasMaxLength(50);
    }
}
