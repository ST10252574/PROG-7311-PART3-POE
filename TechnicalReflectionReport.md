# Technical Reflection Report — GLMS Part 3
**Student:** Sabein Torrez | **Module:** PROG7311 — Programming 3A
**Assessment:** POE Part 3 — Modernisation, Docker & Automated Testing

---

## 1. DevOps & Automated Testing in a CI/CD Pipeline

### Why Automated Testing is Critical

A CI/CD (Continuous Integration/Continuous Deployment) pipeline is the backbone of modern software delivery. Its purpose is to allow developers to merge code changes frequently and deliver them to production automatically and reliably. Automated testing is the safety net that makes this possible.

**Preventing bugs from reaching production:**

When a developer pushes a new commit to the repository, the CI pipeline immediately runs the full test suite — unit tests, integration tests, and any other automated checks. If a single test fails, the pipeline halts and the code is never deployed. This creates an automatic quality gate that operates 24/7 without human intervention.

In the GLMS system specifically:
- The `CurrencyServiceTests` ensure that the USD-to-ZAR conversion math is always correct. If a code change accidentally breaks the rounding or the rate calculation, the test catches it before it reaches a live financial transaction.
- The `FileServiceTests` ensure that only `.pdf` files are ever accepted. A refactor that accidentally removes the extension check would be immediately flagged.
- The `ContractsApiIntegrationTests` call the real API endpoints against an in-memory database and assert HTTP 200/201 status codes and correct JSON responses. Any breaking change to a REST endpoint — a renamed route, a changed response shape, a removed field — is caught before deployment.

Without these tests, a developer changing a line in `CurrencyService.ConvertUsdToZar()` might unknowingly corrupt every new service request's ZAR cost. With automated tests, that bug is discovered in seconds, not discovered by a client in production.

**The Test-Driven Development principle demonstrated:**

The tests in this project cover not just the happy path but edge cases: zero amounts, negative values, `.exe` uploads, null inputs, and empty files. This reflects TDD discipline — thinking about failure modes first, then writing logic to handle them.

---

## 2. Containerisation with Docker

### Solving the "It Works on My Machine" Problem

The phrase "it works on my machine" has historically been the most frustrating phrase in software development. A developer runs the application on their Windows laptop with SQL Server 2019 locally installed, and everything works perfectly. When deployed to a Linux server with a different .NET runtime version, different environment variables, or a different SQL Server configuration, the application crashes.

**How Docker solves this:**

Docker packages the application and all its dependencies — the runtime, the libraries, the operating system layer, the configuration — into a single immutable container image. That image behaves identically on every machine that runs it.

In the GLMS docker-compose.yml:

```
sql-server-db  →  glms-backend-api  →  glms-frontend-web
```

These three containers form a reproducible, isolated environment:

1. **`sql-server-db`** (Container 1): Runs Microsoft SQL Server 2022 on Linux in a fully isolated container. Every developer gets the same database engine version regardless of their OS.

2. **`glms-backend-api`** (Container 2): Built from a multi-stage Dockerfile. The `build` stage uses the full .NET 10 SDK; the `final` stage uses only the lightweight ASP.NET runtime. This keeps the image small. The API connects to `sql-server-db` using Docker's internal DNS — the connection string reads `Server=sql-server-db,1433` which only resolves inside the Docker network.

3. **`glms-frontend-web`** (Container 3): The MVC application. It calls `http://glms-backend-api:8080` — again using Docker's internal service names. The frontend has zero database access.

**Consistency across Dev, Test, and Prod:**

| Environment | Without Docker | With Docker |
|-------------|---------------|-------------|
| Development | Developer's local machine config | Same docker-compose.yml |
| Testing (CI) | Must install SQL Server on CI agent | `docker-compose up` is sufficient |
| Production | Manual server setup, version drift | Same container image from registry |

The `ASPNETCORE_ENVIRONMENT` variable and connection strings are injected via `docker-compose.yml` environment blocks, not hardcoded in source code. This means the same Docker image can be promoted from Dev → Test → Prod simply by changing the environment variables.

**Multi-Stage Builds:**

The Dockerfiles use multi-stage builds deliberately:
- Stage 1 (`build`): Uses `mcr.microsoft.com/dotnet/sdk:10.0` (~700MB). Compiles the code.
- Stage 2 (`publish`): Runs `dotnet publish` to produce a trimmed output.
- Stage 3 (`final`): Uses `mcr.microsoft.com/dotnet/aspnet:10.0` (~200MB). Only the compiled output is copied here.

The final image contains no SDK, no source code, no build tools — only what is needed to run. This reduces the attack surface and image size significantly.

---

## 3. Architectural Transformation Summary

### From Monolith (Part 2) to SOA (Part 3)

| Concern | Part 2 (Monolith) | Part 3 (SOA) |
|---------|-------------------|--------------|
| Database access | MVC Controllers → DbContext directly | API Controllers → Repository → DbContext |
| Business logic | Scattered in Controllers | ContractRulesService, FileService (API layer only) |
| Frontend | Razor Views + DbContext | Razor Views + HttpClient → API |
| Authentication | None | JWT Bearer tokens |
| Scalability | Scale entire app together | Scale API and Web independently |
| API documentation | None | Swagger/OpenAPI at `/swagger` |

The Repository Pattern (`IContractRepository`, `IClientRepository`) separates data access from API controller logic, making the codebase testable and maintainable. The Service Layer (`ICurrencyService`, `IFileService`, `IContractRulesService`) encapsulates business rules away from infrastructure concerns.

---

## Conclusion

Part 3 demonstrates the full production lifecycle of enterprise software: clean REST API architecture, secure JWT authentication, complete test coverage (unit + integration), and Docker-based containerisation that ensures every environment runs identically. These practices are not optional extras — they are the minimum standard for enterprise-grade software delivery.
