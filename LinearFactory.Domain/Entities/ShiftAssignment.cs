using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class ShiftAssignment : BaseEntity
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int WorkShiftId { get; set; }
    public WorkShift WorkShift { get; set; } = null!;

    public DateTime Date { get; set; }
    public bool IsConfirmed { get; set; } = false;
}
