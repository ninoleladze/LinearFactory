using AutoMapper;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

namespace LinearFactory.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null));

        // ProductCategory
        CreateMap<ProductCategory, ProductCategoryDto>()
            .ForMember(d => d.ParentCategoryName, o => o.MapFrom(s => s.ParentCategory != null ? s.ParentCategory.Name : null));

        // BomItem
        CreateMap<BomItem, BomItemDto>()
            .ForMember(d => d.ParentProductName, o => o.MapFrom(s => s.ParentProduct != null ? s.ParentProduct.Name : null))
            .ForMember(d => d.ChildProductName, o => o.MapFrom(s => s.ChildProduct != null ? s.ChildProduct.Name : null));

        // MachineType
        CreateMap<MachineType, MachineTypeDto>();

        // ProductionLine
        CreateMap<ProductionLine, ProductionLineDto>();

        // Machine
        CreateMap<Machine, MachineDto>()
            .ForMember(d => d.MachineTypeName, o => o.MapFrom(s => s.MachineType != null ? s.MachineType.Name : null))
            .ForMember(d => d.ProductionLineName, o => o.MapFrom(s => s.ProductionLine != null ? s.ProductionLine.Name : null));

        // MachineTelemetry
        CreateMap<MachineTelemetry, MachineTelemetryDto>()
            .ForMember(d => d.MachineName, o => o.MapFrom(s => s.Machine != null ? s.Machine.Name : null));

        // Department
        CreateMap<Department, DepartmentDto>()
            .ForMember(d => d.ManagerName, o => o.MapFrom(s => s.Manager != null ? s.Manager.FullName : null))
            .ForMember(d => d.EmployeeCount, o => o.MapFrom(s => s.Employees != null ? s.Employees.Count : 0));

        // Certification
        CreateMap<Certification, CertificationDto>();

        // EmployeeCertification
        CreateMap<EmployeeCertification, EmployeeCertificationDto>()
            .ForMember(d => d.EmployeeName, o => o.MapFrom(s => s.Employee != null ? s.Employee.FullName : null))
            .ForMember(d => d.CertificationName, o => o.MapFrom(s => s.Certification != null ? s.Certification.Name : null));

        // Employee
        CreateMap<Employee, EmployeeDto>()
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department != null ? s.Department.Name : null));

        // Warehouse
        CreateMap<Warehouse, WarehouseDto>()
            .ForMember(d => d.ManagerName, o => o.MapFrom(s => s.Manager != null ? s.Manager.FullName : null));
        CreateMap<Warehouse, WarehouseDetailDto>()
            .ForMember(d => d.ManagerName, o => o.MapFrom(s => s.Manager != null ? s.Manager.FullName : null));

        // WarehouseZone
        CreateMap<WarehouseZone, WarehouseZoneDto>()
            .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.Warehouse != null ? s.Warehouse.Name : null));

        // InventoryItem
        CreateMap<InventoryItem, InventoryItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : null))
            .ForMember(d => d.ProductSKU, o => o.MapFrom(s => s.Product != null ? s.Product.SKU : null))
            .ForMember(d => d.WarehouseZoneName, o => o.MapFrom(s => s.WarehouseZone != null ? s.WarehouseZone.ZoneName : null))
            .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.WarehouseZone != null && s.WarehouseZone.Warehouse != null ? s.WarehouseZone.Warehouse.Name : null));

        // InventoryTransaction
        CreateMap<InventoryTransaction, InventoryTransactionDto>()
            .ForMember(d => d.PerformedByName, o => o.MapFrom(s => s.PerformedBy != null ? s.PerformedBy.FullName : null));

        // ProductionOrder
        CreateMap<ProductionOrder, ProductionOrderDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : null))
            .ForMember(d => d.AssignedEmployeeName, o => o.MapFrom(s => s.AssignedEmployee != null ? s.AssignedEmployee.FullName : null))
            .ForMember(d => d.ProductionLineName, o => o.MapFrom(s => s.ProductionLine != null ? s.ProductionLine.Name : null));

        CreateMap<ProductionOrder, ProductionOrderDetailDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : null))
            .ForMember(d => d.AssignedEmployeeName, o => o.MapFrom(s => s.AssignedEmployee != null ? s.AssignedEmployee.FullName : null))
            .ForMember(d => d.ProductionLineName, o => o.MapFrom(s => s.ProductionLine != null ? s.ProductionLine.Name : null));

        // ProductionStep
        CreateMap<ProductionStep, ProductionStepDto>()
            .ForMember(d => d.MachineName, o => o.MapFrom(s => s.Machine != null ? s.Machine.Name : null));

        // MaintenanceRecord
        CreateMap<MaintenanceRecord, MaintenanceRecordDto>()
            .ForMember(d => d.MachineName, o => o.MapFrom(s => s.Machine != null ? s.Machine.Name : null))
            .ForMember(d => d.PerformedByName, o => o.MapFrom(s => s.PerformedBy != null ? s.PerformedBy.FullName : null));

        // MaintenanceSchedule
        CreateMap<MaintenanceSchedule, MaintenanceScheduleDto>()
            .ForMember(d => d.MachineName, o => o.MapFrom(s => s.Machine != null ? s.Machine.Name : null));

        // QualityInspection
        CreateMap<QualityInspection, QualityInspectionDto>()
            .ForMember(d => d.InspectorName, o => o.MapFrom(s => s.Inspector != null ? s.Inspector.FullName : null))
            .ForMember(d => d.ProductionOrderProductName, o => o.MapFrom(s => s.ProductionOrder != null && s.ProductionOrder.Product != null ? s.ProductionOrder.Product.Name : null));

        // DefectReport
        CreateMap<DefectReport, DefectReportDto>();

        // Supplier
        CreateMap<Supplier, SupplierDto>();

        // PurchaseOrder
        CreateMap<PurchaseOrder, PurchaseOrderDto>()
            .ForMember(d => d.SupplierName, o => o.MapFrom(s => s.Supplier != null ? s.Supplier.CompanyName : null));

        // PurchaseOrderItem
        CreateMap<PurchaseOrderItem, PurchaseOrderItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : null));

        // Customer
        CreateMap<Customer, CustomerDto>();

        // SalesOrder
        CreateMap<SalesOrder, SalesOrderDto>()
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer != null ? s.Customer.CompanyName : null))
            .ForMember(d => d.OrderNumber, o => o.MapFrom(s => s.OrderNumber));

        CreateMap<SalesOrder, SalesOrderDetailDto>()
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer != null ? s.Customer.CompanyName : null));

        // SalesOrderItem
        CreateMap<SalesOrderItem, SalesOrderItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : null));

        // Invoice
        CreateMap<Invoice, InvoiceDto>()
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer != null ? s.Customer.CompanyName : null))
            .ForMember(d => d.OrderNumber, o => o.MapFrom(s => s.SalesOrder != null ? s.SalesOrder.OrderNumber : null));

        CreateMap<Invoice, InvoiceDetailDto>()
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer != null ? s.Customer.CompanyName : null))
            .ForMember(d => d.OrderNumber, o => o.MapFrom(s => s.SalesOrder != null ? s.SalesOrder.OrderNumber : null));

        // InvoiceItem
        CreateMap<InvoiceItem, InvoiceItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : null));

        // Payment
        CreateMap<Payment, PaymentDto>()
            .ForMember(d => d.InvoiceNumber, o => o.MapFrom(s => s.Invoice != null ? s.Invoice.InvoiceNumber : null));

        // Shipment
        CreateMap<Shipment, ShipmentDto>()
            .ForMember(d => d.OrderNumber, o => o.MapFrom(s => s.SalesOrder != null ? s.SalesOrder.OrderNumber : null));

        // ShipmentItem
        CreateMap<ShipmentItem, ShipmentItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.SalesOrderItem != null && s.SalesOrderItem.Product != null ? s.SalesOrderItem.Product.Name : null));

        // PriceList
        CreateMap<PriceList, PriceListDto>();

        // PriceListItem
        CreateMap<PriceListItem, PriceListItemDto>()
            .ForMember(d => d.PriceListName, o => o.MapFrom(s => s.PriceList != null ? s.PriceList.Name : null))
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product != null ? s.Product.Name : null));
    }
}
