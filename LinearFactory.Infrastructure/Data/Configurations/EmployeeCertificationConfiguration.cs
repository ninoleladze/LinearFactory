using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class EmployeeCertificationConfiguration : IEntityTypeConfiguration<EmployeeCertification>
{
    public void Configure(EntityTypeBuilder<EmployeeCertification> builder)
    {
        builder.ToTable("EmployeeCertifications");
        builder.HasKey(ec => new { ec.EmployeeId, ec.CertificationId });
        builder.Property(ec => ec.CertificateNumber).HasMaxLength(50);
        builder.HasOne(ec => ec.Employee)
            .WithMany(e => e.EmployeeCertifications)
            .HasForeignKey(ec => ec.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(ec => ec.Certification)
            .WithMany(c => c.EmployeeCertifications)
            .HasForeignKey(ec => ec.CertificationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
