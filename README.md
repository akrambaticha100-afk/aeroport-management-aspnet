# Aeroport Management — ASP.NET Core MVC

An ASP.NET Core MVC web application for managing airport operations (**Pilots**, **Aircraft**, and **Flights**), built with **Entity Framework Core**, **LINQ to Entities**, **ASP.NET Core Identity (RBAC)**, and **SMTP Email Confirmation & Password Reset**.

## Features

- **Full CRUD Management** for `Pilotes`, `Avions`, and `Vols` backed by SQL Server (`BD_Aeroport`) via Entity Framework Core.
- **LINQ Queries & Dynamic Search**:
  - Filter pilots by name, city, and salary thresholds.
  - Filter flights by month/year (e.g., September 2017) with eager loading (`Include`).
  - Multi-level sorting (pilots by city then salary; aircraft by capacity).
  - Single-field and multi-criteria search across `NomPil`, `PrenomPil`, `VilleDomicile`, `NumTel`, `Email`, and `Salaire`.
- **Authentication & Role-Based Access Control (ASP.NET Core Identity)**:
  - Custom `ApplicationUser` extending `IdentityUser` with `Nom`.
  - Automatic seeding of roles (`Admin`, `User`, `Gerant`, `Vendeur`) and demo accounts at startup.
  - Dynamic navigation bar and server-side `[Authorize(Roles = ...)]` protection (read-only access for `User` on `Pilotes` and `Avions`, full access for `Admin`).
- **Real Email Confirmation & Password Reset**:
  - Custom `IEmailSender` (`Services/EmailSender.cs`) using `SmtpClient`.
  - Mandatory email confirmation (`RequireConfirmedAccount = true`, `RequireUniqueEmail = true`).
  - Forgot Password & Reset Password workflow with configurable 2-hour token lifespan.

## Tech Stack

- **Framework:** ASP.NET Core MVC (.NET 10)
- **ORM:** Entity Framework Core (SQL Server / LocalDB)
- **Auth:** ASP.NET Core Identity + Razor Pages
- **UI:** Razor Views + Bootstrap 5

## Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download)
- SQL Server / SQL Server Express LocalDB

### Setup
1. Clone the repository:
   ```bash
   git clone https://github.com/akrambaticha100-afk/aeroport-management-aspnet.git
   cd aeroport-management-aspnet
   ```
2. Configure your SMTP credentials using **.NET User Secrets** (never commit real passwords to `appsettings.json`):
   ```bash
   cd App_Voyage
   dotnet user-secrets init
   dotnet user-secrets set "Smtp:User" "your.email@gmail.com"
   dotnet user-secrets set "Smtp:Password" "your-16-char-app-password"
   dotnet user-secrets set "Smtp:From" "your.email@gmail.com"
   ```
3. Apply Identity migrations and run the application:
   ```bash
   dotnet ef database update --context App_VoyageContext
   dotnet run
   ```

## Default Demo Accounts
| Role | Email | Password |
|---|---|---|
| Admin | `admin@emsi.ma` | `Admin@123` |
| User | `user@emsi.ma` | `User@123` |
