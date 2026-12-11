<div align="center">

# 🏭 LinearFactory

**A full-stack Manufacturing Execution System (MES) / factory ERP**

From purchasing and stock, through production orders, machines and quality control,
to sales, shipments, invoices and payments, with a dashboard that updates in real time.

[![CI](https://github.com/ninoleladze/LinearFactory/actions/workflows/ci.yml/badge.svg)](https://github.com/ninoleladze/LinearFactory/actions/workflows/ci.yml)
![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![Angular 21](https://img.shields.io/badge/Angular-21-DD0031?logo=angular&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Neon-4169E1?logo=postgresql&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-real--time-0C54C2)
![Docker](https://img.shields.io/badge/Docker-Render-2496ED?logo=docker&logoColor=white)

### [🌐 Live demo](https://linearfactory.onrender.com) · [📘 API docs (Swagger)](https://linearfactory-api.onrender.com/swagger)

</div>

---

## 🔑 Try it

| | |
|---|---|
| **App** | https://linearfactory.onrender.com |
| **Demo login** | `demo@linearfactory.com` / `Demo@12345` (Manager role) |
| **API** | https://linearfactory-api.onrender.com/swagger |

> The app runs on Render's free plan, so the API sleeps after 15 minutes without traffic.
> **The first request can take about 50 seconds** while it wakes up. After that it is fast.

The database is seeded with a fictional car-parts plant, *AutoLine Manufacturing*: 8 departments,
employees, CNC machines with telemetry, products with bills of materials, warehouses, suppliers,
customers, sales orders, invoices and payments. Every screen has real data from the first visit.

---

## 📸 Screenshots

![Dashboard: KPIs, assembly pipeline and live station status](docs/screenshots/dashboard.png)

<table>
  <tr>
    <td width="50%"><b>Production orders</b><br/><img src="docs/screenshots/production.png" alt="Production orders"/></td>
    <td width="50%"><b>Machines (factory floor)</b><br/><img src="docs/screenshots/machines.png" alt="Machines"/></td>
  </tr>
  <tr>
    <td><b>Inventory with low-stock levels</b><br/><img src="docs/screenshots/inventory.png" alt="Inventory"/></td>
    <td><b>Product catalog</b><br/><img src="docs/screenshots/products.png" alt="Products"/></td>
  </tr>
  <tr>
    <td><b>Sales orders</b><br/><img src="docs/screenshots/sales.png" alt="Sales orders"/></td>
    <td><b>Invoices and balances</b><br/><img src="docs/screenshots/invoices.png" alt="Invoices"/></td>
  </tr>
  <tr>
    <td colspan="2" align="center"><b>Sign in</b><br/><img src="docs/screenshots/login.png" alt="Login" width="70%"/></td>
  </tr>
</table>

---

## ✨ What it does

| Module | What it manages |
|---|---|
| 📊 **Dashboard** | KPIs, revenue and production charts, machine status, low-stock alerts, pushed live over SignalR |
| ⚙️ **Production** | Production orders and status flow, production lines and steps, bills of materials (BOM tree) |
| 🛠️ **Machines** | Machine types, status, telemetry, maintenance records and upcoming maintenance |
| ✅ **Quality** | Quality standards, inspections per order, defect reports, quality metrics |
| 📦 **Inventory** | Warehouses and zones, stock levels, adjustments, transfers between warehouses, low-stock list |
| 🚚 **Purchasing** | Suppliers, product-supplier prices, purchase orders |
| 💼 **Sales** | Customers, price lists with quantity breaks, sales orders (tax and price list applied on the server), shipments |
| 💳 **Finance** | Invoices generated from orders and sent by e-mail, payments and refunds, overdue invoices |
| 👥 **People** | Departments, employees, certifications |
| 🔐 **Accounts** | Register, e-mail verification code, login, forgot/reset password, role-based access |

**In numbers:** 19 controllers · 125 REST endpoints · 42 domain entities · 3 SignalR hubs · 5 user roles

---

## 🧱 Architecture

```mermaid
flowchart LR
    subgraph Client["Angular 21 SPA (Render Static Site)"]
        UI[NG-ZORRO UI + Chart.js]
        SR[SignalR client]
    end

    subgraph API["ASP.NET Core 8 API (Docker on Render)"]
        C[Controllers] --> M[MediatR<br/>commands & queries]
        M --> V[FluentValidation<br/>pipeline behavior]
        M --> EF[EF Core]
        H[SignalR hubs]
        ID[Identity + JWT]
    end

    DB[(PostgreSQL<br/>Neon)]
    MAIL[SMTP e-mail]

    UI -- REST + JWT --> C
    SR -- WebSocket --> H
    EF --> DB
    ID --> DB
    API --> MAIL
```

The backend follows **Clean Architecture**. Dependencies point inward:

```
LinearFactory.Domain          Entities and enums. No dependencies.
LinearFactory.Application     CQRS features per module (commands, queries, handlers, validators), DTOs, AutoMapper profiles
LinearFactory.Infrastructure  EF Core DbContext + configurations, migrations, Identity, JWT, e-mail, seed data
LinearFactory.Api             Controllers, SignalR hubs, exception middleware, Program.cs
linearfactory-client          Angular 21 standalone components, signals, guards, interceptors
```

Each feature is a folder such as `Features/Sales/Commands/CreateSalesOrder` with the command, its handler and its validator side by side.

---

## 🛠️ Tech stack

| Layer | Technologies |
|---|---|
| **Backend** | .NET 8, ASP.NET Core Web API, MediatR (CQRS), FluentValidation, AutoMapper, SignalR, Swagger |
| **Data** | EF Core 8, PostgreSQL (Npgsql), ASP.NET Core Identity |
| **Auth** | JWT access tokens + refresh tokens, roles: Admin, Manager, SalesManager, Operator, Inspector |
| **E-mail** | MailKit over SMTP (Gmail app password or a relay such as Brevo) |
| **Frontend** | Angular 21 (standalone components, signals), NG-ZORRO, Chart.js / ng2-charts, `@microsoft/signalr` |
| **DevOps** | Docker, GitHub Actions CI, Render (API + static site), Neon serverless Postgres |

---

## 🚀 Run it locally

**Requirements:** .NET 8 SDK, Node.js 20.19+ (or 22), PostgreSQL 14+.

```bash
git clone https://github.com/ninoleladze/LinearFactory.git
cd LinearFactory

# 1. API: creates the database, applies migrations and seeds demo data on first start
dotnet run --project LinearFactory.Api        # http://localhost:5143/swagger

# 2. Client (in a second terminal)
cd linearfactory-client
npm ci
npm start                                     # http://localhost:4200
```

The default connection string in `LinearFactory.Api/appsettings.json` is
`Host=localhost;Port=5432;Database=linearfactory;Username=postgres;Password=postgres`.
To use your own, override it without touching the file:

```bash
dotnet user-secrets --project LinearFactory.Api init
dotnet user-secrets --project LinearFactory.Api set "ConnectionStrings:DefaultConnection" "Host=...;Database=...;Username=...;Password=..."
```

Quick Postgres with Docker:

```bash
docker run -d --name linearfactory-db -e POSTGRES_PASSWORD=postgres -p 5432:5432 postgres:17
```

Local logins: `admin@linearfactory.com` / `Admin@123456` and `demo@linearfactory.com` / `Demo@12345`.

---

## ⚙️ Configuration

Every setting can be given as an environment variable (`:` becomes `__`):

| Variable | Purpose |
|---|---|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string |
| `JwtSettings__SecretKey` | JWT signing key, at least 32 characters |
| `Cors__AllowedOrigins__0` | URL of the Angular client |
| `FrontendUrl` | Client URL used in e-mail links |
| `Seed__AdminPassword` | Password of the seeded admin account (always set it in production) |
| `Seed__DemoPassword`, `Seed__CreateDemoUser` | Public demo account |
| `EmailSettings__SmtpServer`, `__SmtpPort`, `__SenderEmail`, `__Username`, `__Password` | SMTP for verification codes and invoices |

---

## ☁️ Deployment

| Part | Where | How |
|---|---|---|
| API | Render Web Service (Docker, Frankfurt) | Built from the root [`Dockerfile`](Dockerfile); health check at `/health` |
| Client | Render Static Site | Root `linearfactory-client`, build `npm ci && npx ng build`, publish `dist/linearfactory-client/browser`, rewrite `/*` → `/index.html` |
| Database | Neon PostgreSQL (Frankfurt) | Migrations run automatically when the API starts |

Every push to `main` runs [CI](.github/workflows/ci.yml) (API build + Angular production build) and redeploys both services.

---

## 📁 API overview

| Group | Examples |
|---|---|
| `/api/auth` | `register`, `verify-email`, `login`, `refresh-token`, `forgot-password`, `reset-password`, `me` |
| `/api/dashboard` | `production-overview`, `sales-summary`, `revenue-report`, `machine-status`, `inventory-alerts` |
| `/api/productionorders` | CRUD, `by-status/{status}`, `PATCH {id}/status` |
| `/api/salesorders` | CRUD, confirm, cancel, add/remove items, sales report |
| `/api/invoices` | generate from order, send by e-mail, mark as paid, overdue |
| `/api/inventory` | stock by warehouse, adjust quantity, transfer stock, low stock |
| `/hubs/dashboard`, `/hubs/orders`, `/hubs/notifications` | SignalR real-time channels |

The full list with request and response schemas is in [Swagger](https://linearfactory-api.onrender.com/swagger).

---

<div align="center">

Built by **[Nino Leladze](https://github.com/ninoleladze)**

</div>
