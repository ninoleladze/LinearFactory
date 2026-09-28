using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class MachineTypeConfiguration : IEntityTypeConfiguration<MachineType>
{
    public void Configure(EntityTypeBuilder<MachineType> builder)
    {
        builder.ToTable("MachineTypes");
        builder.Property(t => t.Name).IsRequired().HasMaxLength(100);
        builder.Property(t => t.Manufacturer).HasMaxLength(100);
        builder.Property(t => t.Model).HasMaxLength(100);
    }
}
