# HR Leaves Management

A full‑stack HR leave‑management module for tracking employee leave balances, submitting leave requests, and running an HR approval workflow. The system is split into an **ASP.NET Core 8 Web API** backend and an **Angular 18** single‑page application.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Tech Stack](#tech-stack)
- [Domain Model](#domain-model)
- [Business Rules](#business-rules)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Backend Setup](#backend-setup)
  - [Frontend Setup](#frontend-setup)
- [Configuration](#configuration)
- [API Reference](#api-reference)
- [Project Structure](#project-structure)
- [Seed Data](#seed-data)
- [Notes & Assumptions](#notes--assumptions)

---

## Overview

HR Leaves lets employees view their leave entitlements, apply for leave, and lets HR review, approve, reject, or cancel requests while keeping per‑employee, per‑year balances consistent. It supports accrual‑based leave types (e.g. Vacation earned monthly) and manual balance adjustments ("settlements") for cases such as year‑end resets.

The application is intentionally **auth‑free** for the purpose of this assessment: instead of logging in, the top navigation bar exposes a *"Viewing as"* employee switcher so any seeded employee can be impersonated from the UI.

---

## Features

**Employee**
- **Dashboard** — leave‑balance summary widget (allocated / used / remaining, with accrued‑to‑date for accrued types) and a filterable table of the employee's own leave requests.
- **Apply for Leave** — pick a leave type, date range, and reason; the form shows the live remaining balance for the chosen type and **auto‑saves a draft to `localStorage`** so an in‑progress request survives a page reload.
- **Cancel** a pending or approved request (approved cancellations return the used days to the balance).

**HR / Approvals**
- **Approvals queue** — lists all pending requests with per‑row **Approve / Reject** (with rejection comment) and **bulk approve / reject** for multiple selected requests.
- **Leave Types (HR)** — create and edit leave types, including default days per year and accrual configuration (`IsAccrued`, `AccrualRatePerMonth`).
- **Settlements** — manual balance adjustments recorded with an audit reason.
- **CSV export** — download the (optionally filtered) leave‑request list as a CSV file.

**Cross‑cutting**
- Filtering of leave requests by employee, status, leave type, and date range.
- Automatic weekday‑only day counting (weekends excluded) when computing days requested.
- Overlap detection to prevent double‑booking of leave.
- Interactive Swagger / OpenAPI documentation in development.

---

## Architecture

```
┌─────────────────────────┐         HTTP / JSON          ┌──────────────────────────────┐
│   Angular 18 SPA         │  ───────────────────────►    │   ASP.NET Core 8 Web API      │
│   (PrimeNG, standalone   │                              │   Controllers → Services      │
│    components, signals)   │  ◄───────────────────────    │   → EF Core → SQL Server      │
└─────────────────────────┘         CORS (localhost:4200) └──────────────────────────────┘
                                                                        │
                                                                        ▼
                                                            ┌──────────────────────────┐
                                                            │  SQL Server (LocalDB)     │
                                                            │  HrLeavesDb               │
                                                            └──────────────────────────┘
```

The backend follows a layered design:

- **Controllers** — thin HTTP endpoints; translate `LeaveRequestValidationException` into `400 Bad Request` responses.
- **Services** — business logic (`LeaveRequestService`, `LeaveBalanceService`) plus a pure `WorkdayCalculator` helper.
- **Data** — `AppDbContext` (EF Core) with model configuration, relationships, unique constraints, and seed data.
- **DTOs** — request/response contracts kept separate from the persistence models.

The frontend uses **standalone components** with a feature‑per‑page layout, thin injectable HTTP services per resource, and PrimeNG for UI. Employee selection state is held in a signal‑based `CurrentEmployeeService` persisted to `localStorage`.

---

## Tech Stack

| Layer      | Technology                                                                 |
|------------|----------------------------------------------------------------------------|
| Backend    | .NET 8, ASP.NET Core Web API, C# (nullable + implicit usings enabled)       |
| ORM / Data | Entity Framework Core 8, SQL Server (LocalDB)                               |
| API Docs   | Swashbuckle / Swagger (with annotations)                                    |
| Frontend   | Angular 18 (standalone components, signals), TypeScript 5.5                 |
| UI Library | PrimeNG 18 + `@primeng/themes` (Aura preset), PrimeIcons                    |
| Reactive   | RxJS 7.8                                                                    |
| Testing    | Karma + Jasmine (frontend)                                                  |

---

## Domain Model

| Entity            | Purpose                                                                                          |
|-------------------|--------------------------------------------------------------------------------------------------|
| `Employee`        | Staff member with `FullName`, `Email`, and `HireDate` (used for accrual calculations).           |
| `LeaveType`       | A category of leave (Vacation, Sick, …) with default annual days and optional monthly accrual.   |
| `LeaveBalance`    | Per‑employee, per‑type, per‑year allocation and usage. `RemainingDays = Allocated − Used`.       |
| `LeaveRequest`    | A request for a date range with computed `DaysRequested` and a `LeaveStatus`.                     |
| `LeaveSettlement` | An audit record of a manual balance adjustment made by HR.                                        |
| `LeaveStatus`     | Enum: `Pending`, `Approved`, `Rejected`, `Cancelled` (serialized as strings).                    |

A unique index on `LeaveBalance (EmployeeId, LeaveTypeId, Year)` guarantees one balance row per employee/type/year. All foreign keys use `DeleteBehavior.Restrict`.

---

## Business Rules

Implemented in `LeaveRequestService` / `LeaveBalanceService`:

- **Day counting** — `DaysRequested` is computed server‑side by counting weekdays (Mon–Fri) inclusive between start and end dates; weekends are skipped.
- **Date validation** — start date must be on or before end date.
- **Balance check** — a request is rejected if requested days exceed the remaining balance for that type/year, both at submission and again at approval time.
- **Overlap prevention** — a new request cannot overlap an existing `Pending` or `Approved` request for the same employee.
- **Approval** — approving a request deducts its days from the matching balance's `UsedDays`.
- **Rejection** — records an optional rejection comment; balance is untouched.
- **Cancellation** — cancelling an already‑**approved** request credits the days back to the balance. Already‑closed (rejected/cancelled) requests cannot be cancelled.
- **Bulk review** — non‑pending requests in a bulk operation are silently skipped.
- **Accrual** — for accrued types, `AccruedToDate` is derived from `HireDate` and `AccrualRatePerMonth` up to the current date (or year end for past years).
- **Settlements** — adjust the current‑year balance's `AllocatedDays` (creating the balance row if needed) and write an audit record.

---

## Getting Started

### Prerequisites

- [.NET SDK 8.0](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/) and npm
- [Angular CLI 18](https://angular.dev/tools/cli) (`npm install -g @angular/cli`)
- SQL Server **LocalDB** (bundled with Visual Studio / the SQL Server Express installer) — or update the connection string to point at any SQL Server instance.

### Backend Setup

```bash
cd "backend/HrLeaves.Api"

# Restore packages
dotnet restore

# Apply EF Core migrations (creates the HrLeavesDb database and seeds data)
dotnet ef database update
#   If the EF tools are not installed:  dotnet tool install --global dotnet-ef

# Run the API
dotnet run
```

By default the API listens on `http://localhost:5041` (and `https://localhost:7116`), with Swagger UI served at `/swagger`. CORS is pre‑configured to allow the Angular dev server at `http://localhost:4200`.

> The database schema and seed data are defined via the `InitialCreate` migration and `AppDbContext.SeedData`. Running `dotnet ef database update` is all that's needed to get a populated database.

### Frontend Setup

```bash
cd frontend

# Install dependencies
npm install

# Start the dev server
npm start        # or: ng serve
```

The SPA is served at `http://localhost:4200` and reloads on source changes.

Additional scripts:

```bash
npm run build    # production build → dist/hr-leaves-client
npm test         # run unit tests via Karma/Jasmine
```

---

## Configuration

**Backend** — `backend/HrLeaves.Api/appsettings.json`

```json
"ConnectionStrings": {
  "Default": "Server=(localdb)\\mssqllocaldb;Database=HrLeavesDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Update `Default` to target a different SQL Server instance if you are not using LocalDB.

**Frontend** — `frontend/src/environments/environment.ts`

```ts
export const environment = {
  apiBaseUrl: 'http://localhost:5080/api'
};
```

> **Important:** `apiBaseUrl` must match the URL the backend is actually running on. The API's default HTTP profile is `http://localhost:5041`, so set `apiBaseUrl` to `http://localhost:5041/api` (or launch the API on port 5080) so the two line up. Whatever port you choose for the SPA, ensure it is included in the API's CORS policy (`AllowAngularDev` in `Program.cs`).

---

## API Reference

Base path: `/api`. All enums are serialized as strings. Full interactive docs are available at `/swagger` in development.

### Employees
| Method | Route             | Description                     |
|--------|-------------------|---------------------------------|
| GET    | `/api/employees`  | List all employees.             |

### Leave Types
| Method | Route                    | Description                          |
|--------|--------------------------|--------------------------------------|
| GET    | `/api/leavetypes`        | List all leave types.                |
| POST   | `/api/leavetypes`        | Create a leave type.                 |
| PUT    | `/api/leavetypes/{id}`   | Update a leave type.                 |

### Leave Balances
| Method | Route                                          | Description                                        |
|--------|------------------------------------------------|----------------------------------------------------|
| GET    | `/api/leavebalances?employeeId=&year=`         | List balances, filtered by employee/year (default: current year). |

### Leave Requests
| Method | Route                                                          | Description                                             |
|--------|----------------------------------------------------------------|---------------------------------------------------------|
| GET    | `/api/leaverequests?employeeId=&status=&leaveTypeId=&from=&to=` | List requests with optional filters.                    |
| GET    | `/api/leaverequests/export?...`                                | Download the filtered list as CSV.                      |
| POST   | `/api/leaverequests`                                           | Submit a new request (validated & balance‑checked).     |
| POST   | `/api/leaverequests/{id}/review`                              | Approve or reject a single pending request.             |
| POST   | `/api/leaverequests/bulk-review`                              | Approve or reject multiple pending requests.            |
| POST   | `/api/leaverequests/{id}/cancel`                             | Cancel a pending/approved request.                      |

### Settlements
| Method | Route                             | Description                                    |
|--------|-----------------------------------|------------------------------------------------|
| GET    | `/api/settlements?employeeId=`    | List settlement (adjustment) history.          |
| POST   | `/api/settlements`                | Record a manual balance adjustment.            |

Business‑rule violations return `400 Bad Request` with a JSON body of the shape `{ "message": "..." }`.

---

## Project Structure

```
rashid assessment/
├── backend/
│   └── HrLeaves.Api/
│       ├── Controllers/        # HTTP endpoints (Employees, LeaveTypes, LeaveRequests, LeaveBalances, Settlements)
│       ├── Services/           # Business logic + WorkdayCalculator + validation exception
│       ├── Models/             # EF Core entities and the LeaveStatus enum
│       ├── Dtos/               # Request/response contracts
│       ├── Data/               # AppDbContext, model configuration, seed data
│       ├── Migrations/         # EF Core migrations
│       ├── Program.cs          # DI, CORS, Swagger, JSON options, startup
│       └── appsettings.json    # Connection string & logging
│
└── frontend/
    ├── src/app/
    │   ├── pages/              # dashboard, apply-leave, approvals, leave-types
    │   ├── services/           # HTTP services + current-employee (signal) state
    │   ├── shared/             # leave-balance-widget
    │   ├── models.ts           # TypeScript interfaces mirroring the API DTOs
    │   ├── date-utils.ts       # Timezone-safe ISO date helpers
    │   ├── app.routes.ts       # Route table
    │   └── app.config.ts       # App providers (router, http, PrimeNG theme)
    ├── src/environments/       # environment.ts (apiBaseUrl)
    └── angular.json            # Angular workspace configuration
```

---

## Seed Data

The initial migration seeds:

- **Employees:** Ayesha Khan, Bilal Ahmed, Sara Malik.
- **Leave types:** Vacation (15 days, accrued @ 1.25/month), Sick (10), Maternity (90), Casual (8).
- **Balances:** one row per employee × leave type for the current year, allocated to the type's default with zero used.

This gives you a working dataset immediately after `dotnet ef database update`.

---

## Notes & Assumptions

- **No authentication.** Per the assessment brief, there is no login. The nav bar's *"Viewing as"* selector chooses the acting employee, and the choice is persisted in `localStorage`. There is also no authorization boundary between "employee" and "HR" views.
- **Timezone‑safe dates.** The frontend deliberately formats and parses `yyyy-MM-dd` from local date parts (`date-utils.ts`) to avoid the off‑by‑one‑day shift that `Date.toISOString()` / `new Date('yyyy-MM-dd')` cause in timezones ahead of UTC.
- **Weekend handling.** Only weekdays are counted toward `DaysRequested`; public holidays are not modeled.
- **Draft persistence.** The Apply‑for‑Leave form auto‑saves an in‑progress draft to `localStorage`.
- **Concurrency.** Balance updates are not wrapped in explicit transactions/locks; this is acceptable for the single‑user assessment scope but would need row‑level locking or optimistic concurrency in production.
