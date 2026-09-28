using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using LinearFactory.Application.Interfaces;
using LinearFactory.Domain.Common;
using LinearFactory.Domain.Entities;
using LinearFactory.Infrastructure.Identity;

namespace LinearFactory.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ── Production ──
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<BomItem> BomItems { get; set; }
    public DbSet<ProductionOrder> ProductionOrders { get; set; }
    public DbSet<ProductionStep> ProductionSteps { get; set; }
    public DbSet<ProductionLine> ProductionLines { get; set; }
    public DbSet<WorkShift> WorkShifts { get; set; }

    // ── Machines & Maintenance ──
    public DbSet<Machine> Machines { get; set; }
    public DbSet<MachineType> MachineTypes { get; set; }
    public DbSet<MaintenanceSchedule> MaintenanceSchedules { get; set; }
    public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; }
    public DbSet<MachineTelemetry> MachineTelemetries { get; set; }

    // ── HR ──
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Certification> Certifications { get; set; }
    public DbSet<EmployeeCertification> EmployeeCertifications { get; set; }
    public DbSet<ShiftAssignment> ShiftAssignments { get; set; }

    // ── Inventory & Supply ──
    public DbSet<Warehouse> Warehouses { get; set; }
    public DbSet<WarehouseZone> WarehouseZones { get; set; }
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<ProductSupplier> ProductSuppliers { get; set; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }

    // ── Sales & Customers ──
    public DbSet<Customer> Customers { get; set; }
    public DbSet<ShippingAddress> ShippingAddresses { get; set; }
    public DbSet<SalesOrder> SalesOrders { get; set; }
    public DbSet<SalesOrderItem> SalesOrderItems { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceItem> InvoiceItems { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<PriceList> PriceLists { get; set; }
    public DbSet<PriceListItem> PriceListItems { get; set; }
    public DbSet<Shipment> Shipments { get; set; }
    public DbSet<ShipmentItem> ShipmentItems { get; set; }

    // ── Quality Control ──
    public DbSet<QualityInspection> QualityInspections { get; set; }
    public DbSet<DefectReport> DefectReports { get; set; }
    public DbSet<QualityStandard> QualityStandards { get; set; }
    public DbSet<ProductQualityStandard> ProductQualityStandards { get; set; }

    // ── System ──
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
