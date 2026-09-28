# LinearFactory

**LinearFactory** is a Manufacturing Execution System (MES) / factory ERP. It covers the whole flow of a production company — from purchasing and inventory, through production orders, machines and quality control, to sales, shipments, invoices and payments — with a live dashboard updated in real time.

Backend: **ASP.NET Core 8** with Clean Architecture and CQRS. Frontend: **Angular 21** with NG-ZORRO and Chart.js.

## Modules

| Area | What it manages |
|---|---|
| Production | Production orders, production lines and steps, bill of materials (BOM) |
| Machines | Machine types, status, telemetry, maintenance records and schedules |
| Quality | Quality standards, inspections, defect reports |
| Inventory | Warehouses and zones, inventory items, stock transactions |
| Purchasing | Suppliers, product-supplier links, purchase orders |
| Sales | Customers, price lists, sales orders, shipments |
| Finance | Invoices (sent by e-mail), payments |
| People | Departments, employees, certifications, work shifts |
| Dashboard | KPIs and charts, pushed live through SignalR |

## Features

- **Real-time updates** — SignalR hubs for the dashboard, orders and notifications
- **Authentication** — ASP.NET Identity + JWT access and refresh tokens, e-mail verification, forgot/reset password
- **CQRS** with MediatR, FluentValidation pipeline behavior and AutoMapper
- **Audit log** of changes, file upload, global error-handling middleware
- E-mail sending with MailKit
- Angular UI with NG-ZORRO components, charts (Chart.js / ng2-charts) and animated landing effects

## Tech Stack

- **.NET 8**, ASP.NET Core Web API, SignalR, Swagger
- **EF Core** + SQL Server, ASP.NET Core Identity
- MediatR, FluentValidation, AutoMapper, MailKit
- **Angular 21**, NG-ZORRO, Chart.js, SignalR client

## Project Structure

```
LinearFactory.Api/             Controllers, SignalR hubs, middleware, Program.cs
LinearFactory.Application/     CQRS features per module, DTOs, validators, mappings
LinearFactory.Domain/          Entities and enums
LinearFactory.Infrastructure/  DbContext, migrations, Identity, repositories, e-mail
linearfactory-client/          Angular frontend
```

## Getting Started

```bash
# Backend
dotnet ef database update --project LinearFactory.Infrastructure --startup-project LinearFactory.Api
dotnet run --project LinearFactory.Api

# Frontend
cd linearfactory-client
npm install
npm start      # http://localhost:4200
```

Before running, set these in `LinearFactory.Api/appsettings.json` (or better, with `dotnet user-secrets`):

- `JwtSettings:SecretKey` — any random string of at least 32 characters
- `EmailSettings:SenderEmail` / `EmailSettings:Password` — a Gmail address and an [App Password](https://myaccount.google.com/apppasswords)
