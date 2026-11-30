# NoLemon 🍋🚫

![Version](https://img.shields.io/badge/version-v0.1.0--alpha-yellow?style=flat-square)

> **Eliminating adverse selection and information asymmetry in automotive repair services.**

---

## 🖼️ Prototype Preview

### Virtual Garage & Vehicle Service Passport (Driver View)
![Virtual Garage and Vehicle Passport](docs/images/DemoShowcase1.jpg)

### Active Repair Jobs Board (Workshop View)
![Workshop Repair Jobs Board](docs/images/DemoShowcase2.jpg)

---

## What's Included in `v0.1.0-alpha`

First working backend skeleton of the **NoLemon** Modular Monolith built with **.NET 8**, **Entity Framework Core**, and **PostgreSQL 16**.

### Architecture & Infrastructure
- **Modular Monolith Structure:** Isolated `Vehicles`, `Workshops`, and `Shared/Persistence` modules inside `NoLemon.Api`.
- **Dockerized PostgreSQL 16:** Local database environment orchestrated via `docker-compose.yml` with `/health` connectivity check.
- **Database Schema & Migrations:** Fluent API entity configurations (`IEntityTypeConfiguration<T>`).

### Core Domain API Endpoints
- **Vehicles (Virtual Garage):**
  - `POST /api/vehicles` — Register a vehicle with 17-character VIN validation and uniqueness enforcement.
  - `GET /api/vehicles/{vin}` — Retrieve vehicle passport along with chronological repair history.
- **Workshops & Repair Jobs:**
  - `POST /api/workshops` — Register a repair workshop.
  - `GET /api/workshops` — List workshops with optional `?city=` filtering.
  - `POST /api/workshops/{workshopId}/jobs` — Open a new repair job for a vehicle by VIN.
  - `GET /api/workshops/{workshopId}/jobs` — View active repair jobs on the workshop board (with `?status=` and `?includeCompleted=` filters).
  - `PATCH /api/workshops/{workshopId}/jobs/{jobId}/status` — Transition repair job states (`Accepted` → `WaitingForParts` → `InProgress` → `ReadyForPickup` → `Completed`).


## 📄 Project Documentation
* 🔗 **[Download Project Specification (.docx)](https://polslpl-my.sharepoint.com/:w:/g/personal/mp316168_student_polsl_pl/IQAfJfgpBMMAQqbmYq304HtwAc7Y5ACnszlfyQeztw2vNLg?rtime=6ymwVAw_30g)** *(local repository document)*
