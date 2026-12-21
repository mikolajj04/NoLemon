# NoLemon 🍋🚫

![Version](https://img.shields.io/badge/version-v0.2.0--alpha-yellow?style=flat-square)

> **Eliminating adverse selection and information asymmetry in automotive repair services.**

---

## 🖼️ Prototype Preview

### Virtual Garage & Vehicle Service Passport (Driver View)
![Virtual Garage and Vehicle Passport](docs/images/DemoShowcase1.jpg)

### Active Repair Jobs Board (Workshop View)
![Workshop Repair Jobs Board](docs/images/DemoShowcase2.jpg)

---

## 🛠️ Tech Stack

- **Backend:** .NET 8 (ASP.NET Core Web API), Modular Monolith
- **Database & ORM:** PostgreSQL 16 (Docker via `docker-compose.yml`), Entity Framework Core 8 (`Npgsql.EntityFrameworkCore.PostgreSQL`), Fluent API (`IEntityTypeConfiguration<T>`)
- **Authentication & Security:**
  - Lightweight custom `Auth` module (single `users` table, no heavy `IdentityDbContext`)
  - `IPasswordHasher<User>` (PBKDF2) password hashing
  - `Microsoft.AspNetCore.Authentication.JwtBearer` (`HMAC-SHA256`, `ClockSkew = 30s`, `ValidateOnStart` options validation)
  - Role-Based Access Control (`Driver = 1`, `Workshop = 2`) & Anti-IDOR workshop ownership verification
  - Secret management via .NET **User Secrets** (`Jwt:SecretKey`) — never committed to git
- **Frontend Prototype:** Same-Origin SPA (`NoLemon.Api/wwwroot/index.html`) — Tailwind CSS (CDN) & vanilla JavaScript with login/register modal, JWT session storage, `authFetch` (`Authorization: Bearer`), owned-workshop indicator (`🟡`), and auth-aware demo seeder
- **API Documentation:** Swashbuckle / Swagger UI with `Bearer` security scheme

---

## 🏗️ Architecture & Modules

- **`NoLemon.Api/Modules/Auth`** — `User`, `UserRole`, `UserConfiguration`, `JwtOptions`, `JwtTokenService`, `AuthDtos`, `AuthController`
- **`NoLemon.Api/Modules/Vehicles`** — `Vehicle`, `VehicleConfiguration`, `VehicleDtos`, `VehiclesController`
- **`NoLemon.Api/Modules/WorkShops`** — `Workshop`, `WorkshopConfiguration`, `RepairJob`, `RepairJobStatus`, `RepairJobConfiguration`, `WorkshopDtos`, `WorkshopsController`
- **`NoLemon.Api/Shared/Persistence`** — `AppDbContext` with automatic Fluent API configuration discovery
- **Data Integrity:** `Guid` primary keys, `DeleteBehavior.Restrict` on foreign keys, immutable `record` DTOs, `.AsNoTracking()` projections on `GET` endpoints, and locked status changes after `Completed`.

---

## 🔌 API Endpoints

| Method | Endpoint | Access / Role | Description |
| --- | --- | --- | --- |
| `GET` | `/health` | Public | Check API & PostgreSQL connectivity. |
| `POST` | `/api/auth/register` | Public | Register a `Driver` (`1`) or `Workshop` (`2`) account (lowercase email normalization, unique check, returns JWT). |
| `POST` | `/api/auth/login` | Public | Authenticate user and issue JWT (uniform `401` message on invalid credentials). |
| `POST` | `/api/vehicles` | `[Authorize]` (`Driver` / `Workshop`) | Register a vehicle with 17-character VIN validation and uniqueness enforcement. |
| `GET` | `/api/vehicles/{vin}` | Public | Retrieve public vehicle passport with chronological repair history. |
| `GET` | `/api/workshops` | Public *(optional JWT)* | List workshops with optional `?city=` filter; computes `isOwner` when authenticated. |
| `POST` | `/api/workshops` | `[Authorize(Roles = "Workshop")]` | Register a workshop (`OwnerUserId` assigned exclusively from JWT). |
| `POST` | `/api/workshops/{workshopId}/jobs` | `Workshop` + **Owner** | Open a new repair job for a vehicle by VIN (`403` for non-owners). |
| `GET` | `/api/workshops/{workshopId}/jobs` | `Workshop` + **Owner** | List workshop repair jobs (`?status=`, `?includeCompleted=`, `403` for non-owners). |
| `PATCH` | `/api/workshops/{workshopId}/jobs/{jobId}/status` | `Workshop` + **Owner** | Transition status (`Accepted` → `WaitingForParts` → `InProgress` → `ReadyForPickup` → `Completed`; locked once `Completed`). |

---

## 🚀 Local Setup

1. **Start PostgreSQL:**
   ```bash
   docker compose up -d
   ```
2. **Set your local JWT signing key (at least 32 bytes):**
   ```bash
   dotnet user-secrets set "Jwt:SecretKey" "<your-32+-byte-secret>" --project NoLemon.Api
   ```
3. **Apply EF Core migrations:**
   ```bash
   dotnet ef database update --project NoLemon.Api
   ```
4. **Run the API:**
   ```bash
   dotnet run --project NoLemon.Api --launch-profile http
   ```
   - SPA: `http://localhost:5118`
   - Swagger UI: `http://localhost:5118/swagger` (click **Authorize** and paste your JWT `accessToken`)
   - Health check: `http://localhost:5118/health`

---

## 📄 Project Documentation
* 🔗 **[Download Project Specification (.docx)](https://polslpl-my.sharepoint.com/:w:/g/personal/mp316168_student_polsl_pl/IQAfJfgpBMMAQqbmYq304HtwAc7Y5ACnszlfyQeztw2vNLg?rtime=6ymwVAw_30g)** *(local repository document)*
