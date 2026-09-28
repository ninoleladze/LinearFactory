using LinearFactory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace LinearFactory.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    DbSet<ProductCategory> ProductCategories { get; }
    DbSet<BomItem> BomItems { get; }
    DbSet<ProductionOrder> ProductionOrders { get; }
    DbSet<ProductionStep> ProductionSteps { get; }
    DbSet<ProductionLine> ProductionLines { get; }
    DbSet<WorkShift> WorkShifts { get; }
    DbSet<Machine> Machines { get; }
    DbSet<MachineType> MachineTypes { get; }
    DbSet<MaintenanceSchedule> MaintenanceSchedules { get; }
    DbSet<MaintenanceRecord> MaintenanceRecords { get; }
    DbSet<MachineTelemetry> MachineTelemetries { get; }
    DbSet<Employee> Employees { get; }
    DbSet<Department> Departments { get; }
    DbSet<Certification> Certifications { get; }
    DbSet<EmployeeCertification> EmployeeCertifications { get; }
    DbSet<ShiftAssignment> ShiftAssignments { get; }
    DbSet<Warehouse> Warehouses { get; }
    DbSet<WarehouseZone> WarehouseZones { get; }
    DbSet<InventoryItem> InventoryItems { get; }
    DbSet<InventoryTransaction> InventoryTransactions { get; }
    DbSet<Supplier> Suppliers { get; }
    DbSet<ProductSupplier> ProductSuppliers { get; }
    DbSet<PurchaseOrder> PurchaseOrders { get; }
    DbSet<PurchaseOrderItem> PurchaseOrderItems { get; }
    DbSet<Customer> Customers { get; }
    DbSet<ShippingAddress> ShippingAddresses { get; }
    DbSet<SalesOrder> SalesOrders { get; }
    DbSet<SalesOrderItem> SalesOrderItems { get; }
    DbSet<Invoice> Invoices { get; }
    DbSet<InvoiceItem> InvoiceItems { get; }
    DbSet<Payment> Payments { get; }
    DbSet<PriceList> PriceLists { get; }
    DbSet<PriceListItem> PriceListItems { get; }
    DbSet<Shipment> Shipments { get; }
    DbSet<ShipmentItem> ShipmentItems { get; }
    DbSet<QualityInspection> QualityInspections { get; }
    DbSet<DefectReport> DefectReports { get; }
    DbSet<QualityStandard> QualityStandards { get; }
    DbSet<ProductQualityStandard> ProductQualityStandards { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<Notification> Notifications { get; }

    EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
