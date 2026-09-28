using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Infrastructure.Data.Configurations;

public class ShiftAssignmentConfiguration : IEntityTypeConfiguration<ShiftAssignment>
{
    public void Configure(EntityTypeBuilder<ShiftAssignment> builder)
    {
        builder.ToTable("ShiftAssignments");
        builder.HasOne(s => s.Employee)
            .WithMany(e => e.ShiftAssignments)
            .HasForeignKey(s => s.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.WorkShift)
            .WithMany(w => w.ShiftAssignments)
            .HasForeignKey(s => s.WorkShiftId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
