using LinearFactory.Domain.Entities;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Departments.Any()) return;

        // ══════════════════════════════════════
        // 1. DEPARTMENTS
        // ══════════════════════════════════════
        var departments = new List<Department>
        {
            new() { Name = "Assembly Line", Location = "Building A - Floor 1", Budget = 850000m },
            new() { Name = "Paint Shop", Location = "Building B", Budget = 620000m },
            new() { Name = "Body Welding", Location = "Building A - Floor 2", Budget = 780000m },
            new() { Name = "Quality Control", Location = "Building C", Budget = 420000m },
            new() { Name = "Engine Assembly", Location = "Building D", Budget = 950000m },
            new() { Name = "Logistics & Warehouse", Location = "Building E", Budget = 380000m },
            new() { Name = "Maintenance & Tooling", Location = "Building F", Budget = 510000m },
            new() { Name = "Sales & Distribution", Location = "Office Block", Budget = 290000m },
        };
        context.Departments.AddRange(departments);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 2. EMPLOYEES
        // ══════════════════════════════════════
        var employees = new List<Employee>
        {
            // Assembly Line
            new() { FullName = "Giorgi Beridze", Email = "g.beridze@autoline.ge", Phone = "555101010", DepartmentId = departments[0].Id, Position = "Senior Assembly Technician", HireDate = new DateTime(2019, 3, 15) },
            new() { FullName = "Nino Kapanadze", Email = "n.kapanadze@autoline.ge", Phone = "555101011", DepartmentId = departments[0].Id, Position = "Assembly Operator", HireDate = new DateTime(2021, 6, 1) },
            new() { FullName = "Dato Tsiklauri", Email = "d.tsiklauri@autoline.ge", Phone = "555101012", DepartmentId = departments[0].Id, Position = "Assembly Operator", HireDate = new DateTime(2022, 1, 10) },
            // Paint Shop
            new() { FullName = "Tamara Javakhishvili", Email = "t.javakhishvili@autoline.ge", Phone = "555201010", DepartmentId = departments[1].Id, Position = "Paint Specialist", HireDate = new DateTime(2020, 8, 20) },
            new() { FullName = "Lasha Mchedlidze", Email = "l.mchedlidze@autoline.ge", Phone = "555201011", DepartmentId = departments[1].Id, Position = "Paint Operator", HireDate = new DateTime(2023, 2, 5) },
            // Body Welding
            new() { FullName = "Irakli Shengelia", Email = "i.shengelia@autoline.ge", Phone = "555301010", DepartmentId = departments[2].Id, Position = "Welding Engineer", HireDate = new DateTime(2018, 11, 12) },
            new() { FullName = "Mariam Goglidze", Email = "m.goglidze@autoline.ge", Phone = "555301011", DepartmentId = departments[2].Id, Position = "Welding Operator", HireDate = new DateTime(2022, 7, 1) },
            // Quality Control
            new() { FullName = "Ana Lomidze", Email = "a.lomidze@autoline.ge", Phone = "555401010", DepartmentId = departments[3].Id, Position = "QC Inspector", HireDate = new DateTime(2020, 4, 15) },
            new() { FullName = "Vakhtang Kipiani", Email = "v.kipiani@autoline.ge", Phone = "555401011", DepartmentId = departments[3].Id, Position = "Senior QC Engineer", HireDate = new DateTime(2017, 9, 1) },
            // Engine Assembly
            new() { FullName = "Sandro Tsereteli", Email = "s.tsereteli@autoline.ge", Phone = "555501010", DepartmentId = departments[4].Id, Position = "Engine Specialist", HireDate = new DateTime(2019, 5, 20) },
            new() { FullName = "Elene Dvalishvili", Email = "e.dvalishvili@autoline.ge", Phone = "555501011", DepartmentId = departments[4].Id, Position = "Engine Assembler", HireDate = new DateTime(2023, 3, 15) },
            // Logistics
            new() { FullName = "Zurab Khomasuridze", Email = "z.khomasuridze@autoline.ge", Phone = "555601010", DepartmentId = departments[5].Id, Position = "Warehouse Manager", HireDate = new DateTime(2018, 2, 1) },
            // Maintenance
            new() { FullName = "Levan Papashvili", Email = "l.papashvili@autoline.ge", Phone = "555701010", DepartmentId = departments[6].Id, Position = "Maintenance Lead", HireDate = new DateTime(2017, 6, 10) },
            new() { FullName = "Keti Chkheidze", Email = "k.chkheidze@autoline.ge", Phone = "555701011", DepartmentId = departments[6].Id, Position = "Maintenance Technician", HireDate = new DateTime(2021, 9, 5) },
            // Sales
            new() { FullName = "Mikheil Avaliani", Email = "m.avaliani@autoline.ge", Phone = "555801010", DepartmentId = departments[7].Id, Position = "Sales Manager", HireDate = new DateTime(2020, 1, 15) },
        };
        context.Employees.AddRange(employees);
        await context.SaveChangesAsync();

        // Set department managers
        departments[0].ManagerId = employees[0].Id;
        departments[1].ManagerId = employees[3].Id;
        departments[2].ManagerId = employees[5].Id;
        departments[3].ManagerId = employees[8].Id;
        departments[4].ManagerId = employees[9].Id;
        departments[5].ManagerId = employees[11].Id;
        departments[6].ManagerId = employees[12].Id;
        departments[7].ManagerId = employees[14].Id;
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 3. CERTIFICATIONS
        // ══════════════════════════════════════
        var certifications = new List<Certification>
        {
            new() { Name = "Robotic Welding Operator", IssuingAuthority = "TÜV SÜD", ValidityYears = 3, Description = "MIG/MAG/TIG robotic welding certification" },
            new() { Name = "Automotive Paint Systems", IssuingAuthority = "BASF Coatings", ValidityYears = 2, Description = "Advanced automotive paint application" },
            new() { Name = "CNC Machine Operator", IssuingAuthority = "Siemens", ValidityYears = 3, Description = "CNC lathe and milling certification" },
            new() { Name = "ISO 9001 Internal Auditor", IssuingAuthority = "TÜV Rheinland", ValidityYears = 3, Description = "Quality management system auditing" },
            new() { Name = "Electrical Safety (Low Voltage)", IssuingAuthority = "National Safety Council", ValidityYears = 2, Description = "Safe work with electrical systems up to 1000V" },
            new() { Name = "Forklift Operator License", IssuingAuthority = "OSHA", ValidityYears = 3, Description = "Industrial forklift operation" },
            new() { Name = "First Aid & Emergency Response", IssuingAuthority = "Red Cross Georgia", ValidityYears = 2, Description = "Workplace first aid certification" },
        };
        context.Certifications.AddRange(certifications);
        await context.SaveChangesAsync();

        var empCerts = new List<EmployeeCertification>
        {
            new() { EmployeeId = employees[0].Id, CertificationId = certifications[2].Id, ObtainedDate = new DateTime(2023, 5, 1), ExpiryDate = new DateTime(2026, 5, 1), CertificateNumber = "CNC-2023-0142" },
            new() { EmployeeId = employees[0].Id, CertificationId = certifications[6].Id, ObtainedDate = new DateTime(2024, 1, 15), ExpiryDate = new DateTime(2026, 1, 15), CertificateNumber = "FA-2024-0089" },
            new() { EmployeeId = employees[3].Id, CertificationId = certifications[1].Id, ObtainedDate = new DateTime(2023, 8, 10), ExpiryDate = new DateTime(2025, 8, 10), CertificateNumber = "PAINT-2023-0033" },
            new() { EmployeeId = employees[5].Id, CertificationId = certifications[0].Id, ObtainedDate = new DateTime(2024, 2, 20), ExpiryDate = new DateTime(2027, 2, 20), CertificateNumber = "WELD-2024-0017" },
            new() { EmployeeId = employees[5].Id, CertificationId = certifications[4].Id, ObtainedDate = new DateTime(2023, 11, 5), ExpiryDate = new DateTime(2025, 11, 5), CertificateNumber = "ELEC-2023-0201" },
            new() { EmployeeId = employees[8].Id, CertificationId = certifications[3].Id, ObtainedDate = new DateTime(2022, 6, 15), ExpiryDate = new DateTime(2025, 6, 15), CertificateNumber = "ISO-2022-0056" },
            new() { EmployeeId = employees[11].Id, CertificationId = certifications[5].Id, ObtainedDate = new DateTime(2024, 4, 1), ExpiryDate = new DateTime(2027, 4, 1), CertificateNumber = "FORK-2024-0078" },
            new() { EmployeeId = employees[12].Id, CertificationId = certifications[2].Id, ObtainedDate = new DateTime(2023, 9, 20), ExpiryDate = new DateTime(2026, 9, 20), CertificateNumber = "CNC-2023-0198" },
            new() { EmployeeId = employees[12].Id, CertificationId = certifications[4].Id, ObtainedDate = new DateTime(2024, 3, 10), ExpiryDate = new DateTime(2026, 3, 10), CertificateNumber = "ELEC-2024-0044" },
        };
        context.EmployeeCertifications.AddRange(empCerts);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 4. PRODUCT CATEGORIES
        // ══════════════════════════════════════
        var categories = new List<ProductCategory>
        {
            new() { Name = "Engine Components", Description = "Internal combustion and electric engine parts" },
            new() { Name = "Chassis & Frame", Description = "Structural body and frame components" },
            new() { Name = "Interior", Description = "Dashboard, seats, trim, electronics" },
            new() { Name = "Exterior Body", Description = "Doors, hood, trunk, bumpers, fenders" },
            new() { Name = "Electrical Systems", Description = "Wiring, ECU, sensors, lighting" },
            new() { Name = "Transmission", Description = "Gearbox, clutch, drivetrain components" },
            new() { Name = "Suspension & Brakes", Description = "Shock absorbers, brake discs, calipers" },
            new() { Name = "Finished Vehicles", Description = "Complete assembled vehicles" },
        };
        context.ProductCategories.AddRange(categories);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 5. PRODUCTS
        // ══════════════════════════════════════
        var products = new List<Product>
        {
            // Engine Components
            new() { Name = "Turbocharged 2.0L Engine Block", SKU = "ENG-TB20-001", UnitCost = 4200m, SellingPrice = 6800m, LeadTimeDays = 14, CategoryId = categories[0].Id, ImageUrl = "/images/products/engine/eng-tb20-001.webp" },
            new() { Name = "Cylinder Head Assembly", SKU = "ENG-CHA-002", UnitCost = 1800m, SellingPrice = 2900m, LeadTimeDays = 10, CategoryId = categories[0].Id, ImageUrl = "/images/products/engine/eng-cha-002.webp" },
            new() { Name = "Crankshaft Forged Steel", SKU = "ENG-CRK-003", UnitCost = 650m, SellingPrice = 1100m, LeadTimeDays = 7, CategoryId = categories[0].Id, ImageUrl = "/images/products/engine/eng-crk-003.webp" },
            new() { Name = "Turbocharger Unit", SKU = "ENG-TRB-004", UnitCost = 1200m, SellingPrice = 2100m, LeadTimeDays = 12, CategoryId = categories[0].Id, ImageUrl = "/images/products/engine/eng-trb-004.webp" },
            new() { Name = "Fuel Injection System", SKU = "ENG-FIS-005", UnitCost = 890m, SellingPrice = 1450m, LeadTimeDays = 8, CategoryId = categories[0].Id, ImageUrl = "/images/products/engine/eng-fis-005.webp" },
            // Chassis & Frame
            new() { Name = "Monocoque Steel Frame", SKU = "CHS-MSF-001", UnitCost = 3500m, SellingPrice = 5200m, LeadTimeDays = 18, CategoryId = categories[1].Id, ImageUrl = "/images/products/chassis/chs-msf-001.webp" },
            new() { Name = "Front Subframe Assembly", SKU = "CHS-FSA-002", UnitCost = 980m, SellingPrice = 1600m, LeadTimeDays = 10, CategoryId = categories[1].Id, ImageUrl = "/images/products/chassis/chs-fsa-002.webp" },
            new() { Name = "Rear Subframe Assembly", SKU = "CHS-RSA-003", UnitCost = 870m, SellingPrice = 1400m, LeadTimeDays = 10, CategoryId = categories[1].Id, ImageUrl = "/images/products/chassis/chs-rsa-003.webp" },
            // Interior
            new() { Name = "Leather Seat Set (Full)", SKU = "INT-LSS-001", UnitCost = 2800m, SellingPrice = 4500m, LeadTimeDays = 21, CategoryId = categories[2].Id, ImageUrl = "/images/products/interior/int-lss-001.webp" },
            new() { Name = "Dashboard Assembly", SKU = "INT-DBA-002", UnitCost = 1500m, SellingPrice = 2400m, LeadTimeDays = 14, CategoryId = categories[2].Id, ImageUrl = "/images/products/interior/int-dba-002.webp" },
            new() { Name = "Steering Wheel (Heated)", SKU = "INT-SWH-003", UnitCost = 320m, SellingPrice = 580m, LeadTimeDays = 5, CategoryId = categories[2].Id, ImageUrl = "/images/products/interior/int-swh-003.webp" },
            new() { Name = "Infotainment System 12\"", SKU = "INT-IFS-004", UnitCost = 1100m, SellingPrice = 1900m, LeadTimeDays = 10, CategoryId = categories[2].Id, ImageUrl = "/images/products/interior/int-ifs-004.webp" },
            // Exterior Body
            new() { Name = "Front Door Panel (Left)", SKU = "EXT-FDL-001", UnitCost = 680m, SellingPrice = 1100m, LeadTimeDays = 12, CategoryId = categories[3].Id, ImageUrl = "/images/products/exterior/ext-fdl-001.webp" },
            new() { Name = "Front Door Panel (Right)", SKU = "EXT-FDR-002", UnitCost = 680m, SellingPrice = 1100m, LeadTimeDays = 12, CategoryId = categories[3].Id, ImageUrl = "/images/products/exterior/ext-fdr-002.webp" },
            new() { Name = "Hood Assembly", SKU = "EXT-HOD-003", UnitCost = 520m, SellingPrice = 850m, LeadTimeDays = 8, CategoryId = categories[3].Id, ImageUrl = "/images/products/exterior/ext-hod-003.webp" },
            new() { Name = "Front Bumper (Painted)", SKU = "EXT-FBP-004", UnitCost = 450m, SellingPrice = 780m, LeadTimeDays = 7, CategoryId = categories[3].Id, ImageUrl = "/images/products/exterior/ext-fbp-004.webp" },
            new() { Name = "Rear Bumper (Painted)", SKU = "EXT-RBP-005", UnitCost = 420m, SellingPrice = 720m, LeadTimeDays = 7, CategoryId = categories[3].Id, ImageUrl = "/images/products/exterior/ext-rbp-005.webp" },
            // Electrical
            new() { Name = "ECU Main Controller", SKU = "ELC-ECU-001", UnitCost = 950m, SellingPrice = 1600m, LeadTimeDays = 15, CategoryId = categories[4].Id, ImageUrl = "/images/products/electrical/elc-ecu-001.webp" },
            new() { Name = "Wiring Harness Complete", SKU = "ELC-WHC-002", UnitCost = 380m, SellingPrice = 650m, LeadTimeDays = 10, CategoryId = categories[4].Id, ImageUrl = "/images/products/electrical/elc-whc-002.webp" },
            new() { Name = "LED Headlight Set", SKU = "ELC-LHL-003", UnitCost = 420m, SellingPrice = 750m, LeadTimeDays = 8, CategoryId = categories[4].Id, ImageUrl = "/images/products/electrical/elc-lhl-003.webp" },
            new() { Name = "Battery 12V 80Ah", SKU = "ELC-BAT-004", UnitCost = 180m, SellingPrice = 320m, LeadTimeDays = 3, CategoryId = categories[4].Id, ImageUrl = "/images/products/electrical/elc-bat-004.webp" },
            // Transmission
            new() { Name = "8-Speed Automatic Gearbox", SKU = "TRN-8AT-001", UnitCost = 3800m, SellingPrice = 6200m, LeadTimeDays = 20, CategoryId = categories[5].Id, ImageUrl = "/images/products/transmission/trn-8at-001.webp" },
            new() { Name = "Clutch Assembly Kit", SKU = "TRN-CLK-002", UnitCost = 450m, SellingPrice = 780m, LeadTimeDays = 7, CategoryId = categories[5].Id, ImageUrl = "/images/products/transmission/trn-clk-002.webp" },
            // Suspension & Brakes
            new() { Name = "Front Brake Disc Set", SKU = "SBR-FBD-001", UnitCost = 280m, SellingPrice = 480m, LeadTimeDays = 5, CategoryId = categories[6].Id, ImageUrl = "/images/products/brakes/sbr-fbd-001.webp" },
            new() { Name = "Rear Brake Disc Set", SKU = "SBR-RBD-002", UnitCost = 240m, SellingPrice = 420m, LeadTimeDays = 5, CategoryId = categories[6].Id, ImageUrl = "/images/products/brakes/sbr-rbd-002.webp" },
            new() { Name = "Brake Pad Set (Full)", SKU = "SBR-BPS-003", UnitCost = 120m, SellingPrice = 220m, LeadTimeDays = 3, CategoryId = categories[6].Id, ImageUrl = "/images/products/brakes/sbr-bps-003.webp" },
            new() { Name = "Front Shock Absorber Set", SKU = "SBR-FSA-004", UnitCost = 340m, SellingPrice = 580m, LeadTimeDays = 6, CategoryId = categories[6].Id, ImageUrl = "/images/products/brakes/sbr-fsa-004.webp" },
            new() { Name = "Rear Shock Absorber Set", SKU = "SBR-RSA-005", UnitCost = 290m, SellingPrice = 500m, LeadTimeDays = 6, CategoryId = categories[6].Id, ImageUrl = "/images/products/brakes/sbr-rsa-005.webp" },
            new() { Name = "Spark Plug Set (4pc)", SKU = "ENG-SPK-006", UnitCost = 45m, SellingPrice = 85m, LeadTimeDays = 2, CategoryId = categories[0].Id, ImageUrl = "/images/products/engine/eng-spk-006.webp" },
            new() { Name = "Oil Filter", SKU = "ENG-OLF-007", UnitCost = 15m, SellingPrice = 35m, LeadTimeDays = 2, CategoryId = categories[0].Id, ImageUrl = "/images/products/engine/eng-olf-007.webp" },
            new() { Name = "Air Filter", SKU = "ENG-ARF-008", UnitCost = 25m, SellingPrice = 55m, LeadTimeDays = 2, CategoryId = categories[0].Id, ImageUrl = "/images/products/engine/eng-arf-008.webp" },
            // Finished Vehicles
            new() { Name = "AutoLine Sedan LX", SKU = "VEH-SDN-LX", UnitCost = 28000m, SellingPrice = 42000m, LeadTimeDays = 45, CategoryId = categories[7].Id, ImageUrl = "/images/products/vehicles/veh-sdn-lx.webp" },
            new() { Name = "AutoLine SUV Sport", SKU = "VEH-SUV-SP", UnitCost = 35000m, SellingPrice = 55000m, LeadTimeDays = 50, CategoryId = categories[7].Id, ImageUrl = "/images/products/vehicles/veh-suv-sp.webp" },
            new() { Name = "AutoLine Coupe GT", SKU = "VEH-CPE-GT", UnitCost = 45000m, SellingPrice = 72000m, LeadTimeDays = 60, CategoryId = categories[7].Id, ImageUrl = "/images/products/vehicles/veh-cpe-gt.webp" },
        };
        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 6. BOM — Sedan LX
        // ══════════════════════════════════════
        var sedanId = products.First(p => p.SKU == "VEH-SDN-LX").Id;
        var bomItems = new List<BomItem>
        {
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "ENG-TB20-001").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "TRN-8AT-001").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "CHS-MSF-001").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "INT-LSS-001").Id, Quantity = 1, UnitOfMeasure = "set" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "INT-DBA-002").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "INT-SWH-003").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "INT-IFS-004").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "EXT-FDL-001").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "EXT-FDR-002").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "EXT-HOD-003").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "EXT-FBP-004").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "EXT-RBP-005").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "ELC-ECU-001").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "ELC-WHC-002").Id, Quantity = 1, UnitOfMeasure = "set" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "ELC-LHL-003").Id, Quantity = 1, UnitOfMeasure = "set" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "ELC-BAT-004").Id, Quantity = 1, UnitOfMeasure = "pcs" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "SBR-FBD-001").Id, Quantity = 1, UnitOfMeasure = "set" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "SBR-RBD-002").Id, Quantity = 1, UnitOfMeasure = "set" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "SBR-BPS-003").Id, Quantity = 1, UnitOfMeasure = "set" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "SBR-FSA-004").Id, Quantity = 1, UnitOfMeasure = "set" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "SBR-RSA-005").Id, Quantity = 1, UnitOfMeasure = "set" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "ENG-SPK-006").Id, Quantity = 1, UnitOfMeasure = "set" },
            new() { ParentProductId = sedanId, ChildProductId = products.First(p => p.SKU == "ENG-OLF-007").Id, Quantity = 1, UnitOfMeasure = "pcs" },
        };
        context.BomItems.AddRange(bomItems);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 7. PRODUCTION LINES
        // ══════════════════════════════════════
        var lines = new List<ProductionLine>
        {
            new() { Name = "Assembly Line Alpha", Location = "Building A - North Wing", Capacity = 120 },
            new() { Name = "Assembly Line Beta", Location = "Building A - South Wing", Capacity = 80 },
            new() { Name = "Paint Line 1", Location = "Building B - Main Hall", Capacity = 100 },
            new() { Name = "Welding Cell", Location = "Building A - Floor 2", Capacity = 60 },
            new() { Name = "Engine Line", Location = "Building D - Clean Room", Capacity = 50 },
        };
        context.ProductionLines.AddRange(lines);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 8. MACHINE TYPES
        // ══════════════════════════════════════
        var machineTypes = new List<MachineType>
        {
            new() { Name = "CNC Lathe", Manufacturer = "DMG Mori", Model = "CLX 350", ExpectedLifespanYears = 15 },
            new() { Name = "Robotic Welding Arm", Manufacturer = "KUKA", Model = "KR CYBERTECH", ExpectedLifespanYears = 12 },
            new() { Name = "Paint Spray Robot", Manufacturer = "ABB", Model = "IRB 5500", ExpectedLifespanYears = 10 },
            new() { Name = "Hydraulic Stamping Press", Manufacturer = "Schuler", Model = "TwinServo 2500", ExpectedLifespanYears = 20 },
            new() { Name = "Assembly Conveyor", Manufacturer = "Bosch Rexroth", Model = "VarioFlow Plus", ExpectedLifespanYears = 18 },
            new() { Name = "Engine Test Bench", Manufacturer = "AVL", Model = "PUMA Open 2", ExpectedLifespanYears = 15 },
        };
        context.MachineTypes.AddRange(machineTypes);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 9. MACHINES
        // ══════════════════════════════════════
        var machines = new List<Machine>
        {
            new() { Name = "CNC Lathe #1", SerialNumber = "DM-CLX-2021-001", MachineTypeId = machineTypes[0].Id, Status = MachineStatus.Running, ProductionLineId = lines[4].Id, PurchaseDate = new DateTime(2021, 3, 15), ImageUrl = "/images/machines/cnc-lathe.webp" },
            new() { Name = "CNC Lathe #2", SerialNumber = "DM-CLX-2021-002", MachineTypeId = machineTypes[0].Id, Status = MachineStatus.Running, ProductionLineId = lines[4].Id, PurchaseDate = new DateTime(2021, 3, 15), ImageUrl = "/images/machines/cnc-lathe.webp" },
            new() { Name = "CNC Lathe #3", SerialNumber = "DM-CLX-2022-003", MachineTypeId = machineTypes[0].Id, Status = MachineStatus.Maintenance, ProductionLineId = lines[4].Id, PurchaseDate = new DateTime(2022, 6, 1), ImageUrl = "/images/machines/cnc-lathe.webp" },
            new() { Name = "KUKA Welder Alpha", SerialNumber = "KK-CYB-2020-001", MachineTypeId = machineTypes[1].Id, Status = MachineStatus.Running, ProductionLineId = lines[3].Id, PurchaseDate = new DateTime(2020, 8, 10), ImageUrl = "/images/machines/kuka-welder.webp" },
            new() { Name = "KUKA Welder Beta", SerialNumber = "KK-CYB-2020-002", MachineTypeId = machineTypes[1].Id, Status = MachineStatus.Running, ProductionLineId = lines[3].Id, PurchaseDate = new DateTime(2020, 8, 10), ImageUrl = "/images/machines/kuka-welder.webp" },
            new() { Name = "KUKA Welder Gamma", SerialNumber = "KK-CYB-2023-003", MachineTypeId = machineTypes[1].Id, Status = MachineStatus.Idle, ProductionLineId = lines[3].Id, PurchaseDate = new DateTime(2023, 1, 20), ImageUrl = "/images/machines/kuka-welder.webp" },
            new() { Name = "ABB Paint Robot #1", SerialNumber = "ABB-5500-2021-001", MachineTypeId = machineTypes[2].Id, Status = MachineStatus.Running, ProductionLineId = lines[2].Id, PurchaseDate = new DateTime(2021, 5, 1), ImageUrl = "/images/machines/abb-paint-robot.webp" },
            new() { Name = "ABB Paint Robot #2", SerialNumber = "ABB-5500-2021-002", MachineTypeId = machineTypes[2].Id, Status = MachineStatus.Running, ProductionLineId = lines[2].Id, PurchaseDate = new DateTime(2021, 5, 1), ImageUrl = "/images/machines/abb-paint-robot.webp" },
            new() { Name = "Stamping Press Main", SerialNumber = "SCH-TS25-2019-001", MachineTypeId = machineTypes[3].Id, Status = MachineStatus.Running, ProductionLineId = lines[0].Id, PurchaseDate = new DateTime(2019, 11, 15), ImageUrl = "/images/machines/stamping-press.webp" },
            new() { Name = "Conveyor Line A", SerialNumber = "BR-VFP-2020-001", MachineTypeId = machineTypes[4].Id, Status = MachineStatus.Running, ProductionLineId = lines[0].Id, PurchaseDate = new DateTime(2020, 2, 1), ImageUrl = "/images/machines/conveyor.webp" },
            new() { Name = "Conveyor Line B", SerialNumber = "BR-VFP-2020-002", MachineTypeId = machineTypes[4].Id, Status = MachineStatus.Running, ProductionLineId = lines[1].Id, PurchaseDate = new DateTime(2020, 2, 1), ImageUrl = "/images/machines/conveyor.webp" },
            new() { Name = "Engine Test Bench #1", SerialNumber = "AVL-PO2-2022-001", MachineTypeId = machineTypes[5].Id, Status = MachineStatus.Offline, ProductionLineId = lines[4].Id, PurchaseDate = new DateTime(2022, 9, 1), ImageUrl = "/images/machines/test-bench.webp" },
        };
        context.Machines.AddRange(machines);
        await context.SaveChangesAsync();

        var schedules = new List<MaintenanceSchedule>
        {
            new() { MachineId = machines[0].Id, NextServiceDate = DateTime.UtcNow.AddDays(15), IntervalDays = 90, LastServiceDate = DateTime.UtcNow.AddDays(-75) },
            new() { MachineId = machines[2].Id, NextServiceDate = DateTime.UtcNow.AddDays(2), IntervalDays = 60, LastServiceDate = DateTime.UtcNow.AddDays(-58) },
            new() { MachineId = machines[3].Id, NextServiceDate = DateTime.UtcNow.AddDays(30), IntervalDays = 120, LastServiceDate = DateTime.UtcNow.AddDays(-90) },
            new() { MachineId = machines[6].Id, NextServiceDate = DateTime.UtcNow.AddDays(5), IntervalDays = 45, LastServiceDate = DateTime.UtcNow.AddDays(-40) },
            new() { MachineId = machines[8].Id, NextServiceDate = DateTime.UtcNow.AddDays(12), IntervalDays = 180, LastServiceDate = DateTime.UtcNow.AddDays(-168) },
        };
        context.MaintenanceSchedules.AddRange(schedules);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 10. WAREHOUSES & ZONES
        // ══════════════════════════════════════
        var warehouses = new List<Warehouse>
        {
            new() { Name = "Main Parts Depot", Location = "Building E - Ground Floor", TotalCapacity = 50000, ManagerId = employees[11].Id },
            new() { Name = "Finished Vehicle Storage", Location = "Outdoor Lot A", TotalCapacity = 200, ManagerId = employees[11].Id },
        };
        context.Warehouses.AddRange(warehouses);
        await context.SaveChangesAsync();

        var zones = new List<WarehouseZone>
        {
            new() { WarehouseId = warehouses[0].Id, ZoneName = "Raw Materials", ZoneType = "Raw", Capacity = 20000 },
            new() { WarehouseId = warehouses[0].Id, ZoneName = "Engine Parts", ZoneType = "Raw", Capacity = 8000 },
            new() { WarehouseId = warehouses[0].Id, ZoneName = "Body Panels", ZoneType = "Raw", Capacity = 10000 },
            new() { WarehouseId = warehouses[0].Id, ZoneName = "Quarantine", ZoneType = "Quarantine", Capacity = 2000 },
            new() { WarehouseId = warehouses[0].Id, ZoneName = "Shipping Dock", ZoneType = "Shipping", Capacity = 5000 },
            new() { WarehouseId = warehouses[1].Id, ZoneName = "Ready Vehicles", ZoneType = "Finished", Capacity = 150 },
            new() { WarehouseId = warehouses[1].Id, ZoneName = "Pre-Delivery Inspection", ZoneType = "Quarantine", Capacity = 50 },
        };
        context.WarehouseZones.AddRange(zones);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 11. INVENTORY ITEMS
        // ══════════════════════════════════════
        var inventoryItems = new List<InventoryItem>
        {
            new() { ProductId = products.First(p => p.SKU == "SBR-BPS-003").Id, WarehouseZoneId = zones[0].Id, Quantity = 12, MinimumStock = 50, MaximumStock = 200, UnitCost = 120m },
            new() { ProductId = products.First(p => p.SKU == "ENG-SPK-006").Id, WarehouseZoneId = zones[1].Id, Quantity = 8, MinimumStock = 40, MaximumStock = 160, UnitCost = 45m },
            new() { ProductId = products.First(p => p.SKU == "ENG-OLF-007").Id, WarehouseZoneId = zones[1].Id, Quantity = 45, MinimumStock = 60, MaximumStock = 300, UnitCost = 15m },
            new() { ProductId = products.First(p => p.SKU == "ENG-ARF-008").Id, WarehouseZoneId = zones[1].Id, Quantity = 38, MinimumStock = 50, MaximumStock = 250, UnitCost = 25m },
            new() { ProductId = products.First(p => p.SKU == "ELC-BAT-004").Id, WarehouseZoneId = zones[0].Id, Quantity = 22, MinimumStock = 30, MaximumStock = 100, UnitCost = 180m },
            new() { ProductId = products.First(p => p.SKU == "ENG-TB20-001").Id, WarehouseZoneId = zones[1].Id, Quantity = 18, MinimumStock = 10, MaximumStock = 40, UnitCost = 4200m },
            new() { ProductId = products.First(p => p.SKU == "TRN-8AT-001").Id, WarehouseZoneId = zones[1].Id, Quantity = 14, MinimumStock = 8, MaximumStock = 30, UnitCost = 3800m },
            new() { ProductId = products.First(p => p.SKU == "INT-LSS-001").Id, WarehouseZoneId = zones[0].Id, Quantity = 25, MinimumStock = 10, MaximumStock = 50, UnitCost = 2800m },
            new() { ProductId = products.First(p => p.SKU == "CHS-MSF-001").Id, WarehouseZoneId = zones[2].Id, Quantity = 10, MinimumStock = 5, MaximumStock = 20, UnitCost = 3500m },
            new() { ProductId = products.First(p => p.SKU == "EXT-FBP-004").Id, WarehouseZoneId = zones[2].Id, Quantity = 35, MinimumStock = 15, MaximumStock = 60, UnitCost = 450m },
            new() { ProductId = products.First(p => p.SKU == "SBR-FBD-001").Id, WarehouseZoneId = zones[0].Id, Quantity = 40, MinimumStock = 20, MaximumStock = 80, UnitCost = 280m },
            new() { ProductId = products.First(p => p.SKU == "ELC-ECU-001").Id, WarehouseZoneId = zones[0].Id, Quantity = 15, MinimumStock = 8, MaximumStock = 30, UnitCost = 950m },
            new() { ProductId = products.First(p => p.SKU == "VEH-SDN-LX").Id, WarehouseZoneId = zones[5].Id, Quantity = 7, MinimumStock = 3, MaximumStock = 20, UnitCost = 28000m },
            new() { ProductId = products.First(p => p.SKU == "VEH-SUV-SP").Id, WarehouseZoneId = zones[5].Id, Quantity = 4, MinimumStock = 2, MaximumStock = 15, UnitCost = 35000m },
            new() { ProductId = products.First(p => p.SKU == "VEH-CPE-GT").Id, WarehouseZoneId = zones[5].Id, Quantity = 2, MinimumStock = 1, MaximumStock = 8, UnitCost = 45000m },
        };
        context.InventoryItems.AddRange(inventoryItems);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 12. SUPPLIERS
        // ══════════════════════════════════════
        var suppliers = new List<Supplier>
        {
            new() { CompanyName = "Bosch Automotive Parts", ContactPerson = "Hans Mueller", Email = "orders@bosch-auto.de", Phone = "+49301234567", Country = "Germany", Rating = 4.8 },
            new() { CompanyName = "Continental AG", ContactPerson = "Klaus Weber", Email = "supply@continental.de", Phone = "+49511987654", Country = "Germany", Rating = 4.5 },
            new() { CompanyName = "Denso Corporation", ContactPerson = "Takeshi Yamamoto", Email = "export@denso.co.jp", Phone = "+81561234567", Country = "Japan", Rating = 4.9 },
            new() { CompanyName = "BorgWarner Inc.", ContactPerson = "James Wilson", Email = "sales@borgwarner.com", Phone = "+12485551234", Country = "USA", Rating = 4.3 },
            new() { CompanyName = "BASF Coatings", ContactPerson = "Maria Schmidt", Email = "coatings@basf.de", Phone = "+49621555678", Country = "Germany", Rating = 4.7 },
            new() { CompanyName = "Thyssenkrupp Steel", ContactPerson = "Otto Braun", Email = "steel@thyssenkrupp.de", Phone = "+49201444555", Country = "Germany", Rating = 4.4 },
        };
        context.Suppliers.AddRange(suppliers);
        await context.SaveChangesAsync();

        var prodSuppliers = new List<ProductSupplier>
        {
            new() { ProductId = products.First(p => p.SKU == "ENG-FIS-005").Id, SupplierId = suppliers[0].Id, UnitPrice = 870m, LeadTimeDays = 10, IsPreferred = true },
            new() { ProductId = products.First(p => p.SKU == "SBR-BPS-003").Id, SupplierId = suppliers[1].Id, UnitPrice = 110m, LeadTimeDays = 7, IsPreferred = true },
            new() { ProductId = products.First(p => p.SKU == "ENG-SPK-006").Id, SupplierId = suppliers[2].Id, UnitPrice = 42m, LeadTimeDays = 14, IsPreferred = true },
            new() { ProductId = products.First(p => p.SKU == "ENG-TRB-004").Id, SupplierId = suppliers[3].Id, UnitPrice = 1150m, LeadTimeDays = 15, IsPreferred = true },
            new() { ProductId = products.First(p => p.SKU == "CHS-MSF-001").Id, SupplierId = suppliers[5].Id, UnitPrice = 3400m, LeadTimeDays = 20, IsPreferred = true },
        };
        context.ProductSuppliers.AddRange(prodSuppliers);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 13. CUSTOMERS (Dealers)
        // ══════════════════════════════════════
        var customers = new List<Customer>
        {
            new() { CompanyName = "Tbilisi Auto Gallery", ContactPerson = "Giga Kvaratskhelia", Email = "orders@tbilisiauto.ge", Phone = "555111222", TaxId = "GE-100200300", CreditLimit = 500000m },
            new() { CompanyName = "Batumi Motors", ContactPerson = "Archil Lortkipanidze", Email = "sales@batumimotors.ge", Phone = "555222333", TaxId = "GE-100300400", CreditLimit = 300000m },
            new() { CompanyName = "Kutaisi Drive", ContactPerson = "Tamaz Megrelidze", Email = "info@kutaisidrive.ge", Phone = "555333444", TaxId = "GE-100400500", CreditLimit = 250000m },
            new() { CompanyName = "Euro Motors Tbilisi", ContactPerson = "David Khvichia", Email = "fleet@euromotors.ge", Phone = "555444555", TaxId = "GE-100500600", CreditLimit = 800000m },
            new() { CompanyName = "Caucasus Auto Import", ContactPerson = "Levan Janashia", Email = "orders@caucasusauto.ge", Phone = "555555666", TaxId = "GE-100600700", CreditLimit = 1000000m },
        };
        context.Customers.AddRange(customers);
        await context.SaveChangesAsync();

        var addresses = new List<ShippingAddress>
        {
            new() { CustomerId = customers[0].Id, AddressLine = "26 Rustaveli Ave", City = "Tbilisi", Country = "Georgia", PostalCode = "0108", IsDefault = true },
            new() { CustomerId = customers[1].Id, AddressLine = "15 Gorgiladze St", City = "Batumi", Region = "Adjara", Country = "Georgia", PostalCode = "6000", IsDefault = true },
            new() { CustomerId = customers[2].Id, AddressLine = "8 Tsereteli Ave", City = "Kutaisi", Region = "Imereti", Country = "Georgia", PostalCode = "4600", IsDefault = true },
            new() { CustomerId = customers[3].Id, AddressLine = "42 Vazha-Pshavela Ave", City = "Tbilisi", Country = "Georgia", PostalCode = "0186", IsDefault = true },
            new() { CustomerId = customers[4].Id, AddressLine = "Industrial Zone, Block 7", City = "Tbilisi", Country = "Georgia", PostalCode = "0159", IsDefault = true },
        };
        context.ShippingAddresses.AddRange(addresses);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 14. QUALITY STANDARDS
        // ══════════════════════════════════════
        var standards = new List<QualityStandard>
        {
            new() { Name = "Dimensional Tolerance", Code = "QS-DIM-001", Description = "Part dimensions within specified tolerance", Category = "Dimensional" },
            new() { Name = "Paint Thickness", Code = "QS-PNT-001", Description = "Paint layer thickness measurement", Category = "Surface" },
            new() { Name = "Weld Integrity", Code = "QS-WLD-001", Description = "Weld joint strength and penetration test", Category = "Structural" },
            new() { Name = "Torque Specification", Code = "QS-TRQ-001", Description = "Bolt torque within specification", Category = "Assembly" },
        };
        context.QualityStandards.AddRange(standards);
        await context.SaveChangesAsync();

        var prodStandards = new List<ProductQualityStandard>
        {
            new() { ProductId = products.First(p => p.SKU == "ENG-CRK-003").Id, QualityStandardId = standards[0].Id, MinThreshold = -0.02m, MaxThreshold = 0.02m },
            new() { ProductId = products.First(p => p.SKU == "EXT-FBP-004").Id, QualityStandardId = standards[1].Id, MinThreshold = 80m, MaxThreshold = 120m },
            new() { ProductId = products.First(p => p.SKU == "CHS-MSF-001").Id, QualityStandardId = standards[2].Id, MinThreshold = 95m, MaxThreshold = 100m },
        };
        context.ProductQualityStandards.AddRange(prodStandards);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 15. PRICE LIST
        // ══════════════════════════════════════
        var priceList = new PriceList
        {
            Name = "2026 Dealer Price List",
            Currency = "GEL",
            ValidFrom = new DateTime(2026, 1, 1),
            ValidTo = new DateTime(2026, 12, 31),
            IsActive = true
        };
        context.PriceLists.Add(priceList);
        await context.SaveChangesAsync();

        var priceItems = new List<PriceListItem>
        {
            new() { PriceListId = priceList.Id, ProductId = products.First(p => p.SKU == "VEH-SDN-LX").Id, Price = 42000m, MinQuantity = 1, Discount = 0 },
            new() { PriceListId = priceList.Id, ProductId = products.First(p => p.SKU == "VEH-SDN-LX").Id, Price = 39500m, MinQuantity = 5, Discount = 6 },
            new() { PriceListId = priceList.Id, ProductId = products.First(p => p.SKU == "VEH-SUV-SP").Id, Price = 55000m, MinQuantity = 1, Discount = 0 },
            new() { PriceListId = priceList.Id, ProductId = products.First(p => p.SKU == "VEH-SUV-SP").Id, Price = 51500m, MinQuantity = 3, Discount = 6.4m },
            new() { PriceListId = priceList.Id, ProductId = products.First(p => p.SKU == "VEH-CPE-GT").Id, Price = 72000m, MinQuantity = 1, Discount = 0 },
        };
        context.PriceListItems.AddRange(priceItems);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 16. PRODUCTION ORDERS
        // ══════════════════════════════════════
        var prodOrders = new List<ProductionOrder>
        {
            new() { ProductId = products.First(p => p.SKU == "VEH-SDN-LX").Id, Quantity = 10, Status = OrderStatus.InProgress, Priority = 4, StartDate = DateTime.UtcNow.AddDays(-10), DueDate = DateTime.UtcNow.AddDays(20), AssignedEmployeeId = employees[0].Id, ProductionLineId = lines[0].Id },
            new() { ProductId = products.First(p => p.SKU == "VEH-SUV-SP").Id, Quantity = 5, Status = OrderStatus.InProgress, Priority = 3, StartDate = DateTime.UtcNow.AddDays(-5), DueDate = DateTime.UtcNow.AddDays(30), AssignedEmployeeId = employees[1].Id, ProductionLineId = lines[1].Id },
            new() { ProductId = products.First(p => p.SKU == "VEH-CPE-GT").Id, Quantity = 3, Status = OrderStatus.Pending, Priority = 5, StartDate = DateTime.UtcNow.AddDays(5), DueDate = DateTime.UtcNow.AddDays(45), AssignedEmployeeId = employees[9].Id, ProductionLineId = lines[0].Id },
            new() { ProductId = products.First(p => p.SKU == "ENG-TB20-001").Id, Quantity = 20, Status = OrderStatus.InProgress, Priority = 4, StartDate = DateTime.UtcNow.AddDays(-3), DueDate = DateTime.UtcNow.AddDays(14), AssignedEmployeeId = employees[9].Id, ProductionLineId = lines[4].Id },
            new() { ProductId = products.First(p => p.SKU == "CHS-MSF-001").Id, Quantity = 15, Status = OrderStatus.Completed, Priority = 3, StartDate = DateTime.UtcNow.AddDays(-30), DueDate = DateTime.UtcNow.AddDays(-5), CompletedDate = DateTime.UtcNow.AddDays(-7), AssignedEmployeeId = employees[5].Id, ProductionLineId = lines[3].Id },
        };
        context.ProductionOrders.AddRange(prodOrders);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 17. SALES ORDERS
        // ══════════════════════════════════════
        var salesOrders = new List<SalesOrder>
        {
            new() { CustomerId = customers[0].Id, ShippingAddressId = addresses[0].Id, OrderNumber = "SO-2026-0001", OrderDate = DateTime.UtcNow.AddDays(-20), Status = SalesOrderStatus.Delivered, SubTotal = 126000m, TaxAmount = 22680m, TotalAmount = 148680m },
            new() { CustomerId = customers[3].Id, ShippingAddressId = addresses[3].Id, OrderNumber = "SO-2026-0002", OrderDate = DateTime.UtcNow.AddDays(-10), Status = SalesOrderStatus.Shipped, SubTotal = 165000m, TaxAmount = 29700m, TotalAmount = 194700m },
            new() { CustomerId = customers[4].Id, ShippingAddressId = addresses[4].Id, OrderNumber = "SO-2026-0003", OrderDate = DateTime.UtcNow.AddDays(-5), Status = SalesOrderStatus.Confirmed, SubTotal = 216000m, TaxAmount = 38880m, TotalAmount = 254880m },
            new() { CustomerId = customers[1].Id, ShippingAddressId = addresses[1].Id, OrderNumber = "SO-2026-0004", OrderDate = DateTime.UtcNow.AddDays(-2), Status = SalesOrderStatus.Draft, SubTotal = 84000m, TaxAmount = 15120m, TotalAmount = 99120m },
            new() { CustomerId = customers[2].Id, ShippingAddressId = addresses[2].Id, OrderNumber = "SO-2026-0005", OrderDate = DateTime.UtcNow.AddDays(-1), Status = SalesOrderStatus.Draft, SubTotal = 55000m, TaxAmount = 9900m, TotalAmount = 64900m },
        };
        context.SalesOrders.AddRange(salesOrders);
        await context.SaveChangesAsync();

        var soItems = new List<SalesOrderItem>
        {
            new() { SalesOrderId = salesOrders[0].Id, ProductId = products.First(p => p.SKU == "VEH-SDN-LX").Id, Quantity = 3, UnitPrice = 42000m, Discount = 0, LineTotal = 126000m },
            new() { SalesOrderId = salesOrders[1].Id, ProductId = products.First(p => p.SKU == "VEH-SUV-SP").Id, Quantity = 3, UnitPrice = 55000m, Discount = 0, LineTotal = 165000m },
            new() { SalesOrderId = salesOrders[2].Id, ProductId = products.First(p => p.SKU == "VEH-CPE-GT").Id, Quantity = 3, UnitPrice = 72000m, Discount = 0, LineTotal = 216000m },
            new() { SalesOrderId = salesOrders[3].Id, ProductId = products.First(p => p.SKU == "VEH-SDN-LX").Id, Quantity = 2, UnitPrice = 42000m, Discount = 0, LineTotal = 84000m },
            new() { SalesOrderId = salesOrders[4].Id, ProductId = products.First(p => p.SKU == "VEH-SUV-SP").Id, Quantity = 1, UnitPrice = 55000m, Discount = 0, LineTotal = 55000m },
        };
        context.SalesOrderItems.AddRange(soItems);
        await context.SaveChangesAsync();

        // ══════════════════════════════════════
        // 18. INVOICES & PAYMENTS
        // ══════════════════════════════════════
        var invoices = new List<Invoice>
        {
            new() { SalesOrderId = salesOrders[0].Id, CustomerId = customers[0].Id, InvoiceNumber = "INV-2026-0001", IssueDate = DateTime.UtcNow.AddDays(-18), DueDate = DateTime.UtcNow.AddDays(-3), Status = InvoiceStatus.Paid, SubTotal = 126000m, TaxAmount = 22680m, TotalAmount = 148680m, PaidAmount = 148680m },
            new() { SalesOrderId = salesOrders[1].Id, CustomerId = customers[3].Id, InvoiceNumber = "INV-2026-0002", IssueDate = DateTime.UtcNow.AddDays(-8), DueDate = DateTime.UtcNow.AddDays(7), Status = InvoiceStatus.Sent, SubTotal = 165000m, TaxAmount = 29700m, TotalAmount = 194700m, PaidAmount = 0 },
        };
        context.Invoices.AddRange(invoices);
        await context.SaveChangesAsync();

        var payment = new Payment
        {
            InvoiceId = invoices[0].Id,
            Amount = 148680m,
            PaymentDate = DateTime.UtcNow.AddDays(-5),
            Method = PaymentMethod.BankTransfer,
            Status = PaymentStatus.Completed,
            TransactionReference = "BT-2026-04-15-001"
        };
        context.Payments.Add(payment);
        await context.SaveChangesAsync();
    }
}
