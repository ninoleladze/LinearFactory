using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class DefectReportConfiguration : IEntityTypeConfiguration<DefectReport>
{
    public void Configure(EntityTypeBuilder<DefectReport> builder)
    {
        builder.ToTable("DefectReports");
        builder.Property(d => d.Description).IsRequired().HasMaxLength(1000);
        builder.Property(d => d.RootCause).HasMaxLength(500);
        builder.Property(d => d.CorrectiveAction).HasMaxLength(500);
        builder.HasOne(d => d.Inspection)
            .WithMany(q => q.DefectReports)
            .HasForeignKey(d => d.InspectionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
