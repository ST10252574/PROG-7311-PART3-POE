# GLMS Part 3 — Global Logistics Management System
**Student:** Sabein Torrez | PROG7311 — Enterprise Application Development

## Solution Structure

```
GLMSSolution/
├── SabeinGLMS.API/          # ASP.NET Core Web API (Backend — connects to SQL Server)
├── SabeinGLMS.Web/          # ASP.NET Core MVC (Frontend — calls API via HttpClient)
├── SabeinGLMS.Tests/        # xUnit test project (Unit + Integration tests)
├── docker-compose.yml        # Spins up: SQL Server + API + Web
├── GLMSSolution.sln          # Visual Studio solution file
└── TechnicalReflectionReport.md
```

## Quick Start (Docker)

```bash
docker-compose up --build
```

| Service | URL |
|---------|-----|
| Web App (MVC) | http://localhost:5000 |
| REST API | http://localhost:5001 |
| Swagger UI | http://localhost:5001/swagger |

**Login credentials:** `admin` / `GLMS@2026`

## Run Locally (Without Docker)

1. Start SQL Server (or update connection string in `appsettings.json`)
2. Run the API: `cd SabeinGLMS.API && dotnet run`
3. Run the Web: `cd SabeinGLMS.Web && dotnet run`

## Client-Side Libraries (Bootstrap / jQuery)

Copy the `wwwroot/lib/` folder from Part 2 into `SabeinGLMS.Web/wwwroot/lib/`  
OR run: `dotnet tool install -g Microsoft.Web.LibraryManager.Cli && libman restore`

## Run Tests

```bash
dotnet test SabeinGLMS.Tests/SabeinGLMS.Tests.csproj
```

Expected: **15+ tests, all passing (green).**

## Architecture

```
[Browser]
    ↓ HTTP
[SabeinGLMS.Web — MVC]  ←— NO DATABASE ACCESS
    ↓ HttpClient + JWT Bearer
[SabeinGLMS.API — REST API]
    ↓ Entity Framework Core
[SQL Server — Docker Container]
```

## Part 3 Requirements Checklist

- [x] Web API with GET/POST/PATCH/DELETE endpoints + Swagger
- [x] Repository Pattern + Service Layer in API
- [x] MVC fully decoupled — zero DbContext references
- [x] MVC uses HttpClient for all data access
- [x] JWT authentication (login at `/api/auth/login`)
- [x] Integration tests (call real API endpoints, assert 200/201)
- [x] Unit tests (currency math, file validation, contract rules)
- [x] Dockerfile for API (multi-stage build)
- [x] Dockerfile for Web (multi-stage build)
- [x] docker-compose.yml with 3 containers + internal networking
- [x] Technical Reflection Report
