using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class CertificationConfiguration : IEntityTypeConfiguration<Certification>
{
    public void Configure(EntityTypeBuilder<Certification> builder)
    {
        builder.ToTable("Certifications");
        builder.Property(c => c.Name).IsRequired().HasMaxLength(150);
        builder.Property(c => c.IssuingAuthority).HasMaxLength(100);
        builder.Property(c => c.Description).HasMaxLength(500);
    }
}
