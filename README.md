# WebAppApi

Production-oriented ASP.NET Core 10 REST API for secure authentication and employee management, structured with Clean Architecture.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## Architecture

```
src/
  WebAppApi.Domain/          # Entities, Result types, domain exceptions
  WebAppApi.Application/     # Use cases, DTOs, validators, abstractions
  WebAppApi.Infrastructure/  # EF Core, JWT, password hashing, repositories
  WebAppApi.Api/             # Controllers, middleware, composition root
tests/
  WebAppApi.UnitTests/       # xUnit + NSubstitute + FluentAssertions
```

### Authentication Sequence

```mermaid
sequenceDiagram
    autonumber
    participant Client
    participant AuthController
    participant AuthService
    participant DbContext
    participant SQLServer
    participant JWT as JWT Middleware

    Client->>AuthController: POST /api/v1/Auth/register
    AuthController->>AuthService: RegisterUser(dto)
    AuthService->>DbContext: Check email exists
    AuthService->>DbContext: Add user (hashed password)
    DbContext->>SQLServer: INSERT AccountUsers
    AuthService-->>Client: ResponseResult (201)

    Client->>AuthController: POST /api/v1/Auth/login
    AuthController->>AuthService: LoginUser(dto)
    AuthService->>DbContext: Find user by email
    AuthService->>AuthService: Verify password hash
    AuthService->>AuthService: Generate JWT (30 min)
    AuthService-->>Client: ResponseResult + token

    Client->>JWT: GET /api/v1/Employee/... + Bearer token
    JWT->>JWT: Validate signature, issuer, audience, expiry
    JWT->>AuthController: Authorized request
    AuthController-->>Client: Employee data
```

---

## Quick start

```bash
git clone https://github.com/GiorgiKavtaradze-prog/WebAppApi.git
cd WebAppApi

dotnet restore WebAppApi.slnx
dotnet run --project src/WebAppApi.Api/WebAppApi.Api.csproj
```

Scalar UI (Development): `http://localhost:5159/scalar`
OpenAPI document: `http://localhost:5159/openapi/v1.json`
Health check: `http://localhost:5159/health`

Migrations apply automatically on startup.

## Configuration

| Setting | Source | Notes |
|---------|--------|-------|
| `ConnectionStrings:DefaultConnection` | `appsettings.json` / env | SQL Server connection |
| `JWT:Issuer` / `Audience` / `Key` | User Secrets (recommended) or env | Key must be ≥ 32 characters |
| `Cors:AllowedOrigins` | config | Browser client origins |
| `RateLimiting` | config | Auth endpoint fixed-window limits |

**Development** uses `appsettings.Development.json` with a local-only JWT key.
**Production** must supply secrets via environment variables or a secret store:

```bash
dotnet user-secrets set "JWT:Key" "<64-char-random-secret>" --project src/WebAppApi.Api
```

Environment variable examples:

- `ConnectionStrings__DefaultConnection`
- `JWT__Key`, `JWT__Issuer`, `JWT__Audience`

## API surface

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/api/v1/Auth/register` | No | Create account |
| POST | `/api/v1/Auth/login` | No | Issue JWT |
| GET | `/api/v1/Employee` | JWT | Paged list (`pageNumber`, `pageSize`) |
| GET | `/api/v1/Employee/{id}` | JWT | Get by id |
| POST | `/api/v1/Employee` | JWT | Create |
| PUT | `/api/v1/Employee/{id}` | JWT | Update by id |
| DELETE | `/api/v1/Employee/{id}` | JWT | Delete |

All endpoints return `ResponseResult<T>`:

```json
{ "data": {}, "message": "...", "status": true, "meta": null }
```

### Example workflow

```bash
BASE=http://localhost:5159

curl -s -X POST $BASE/api/v1/Auth/register \
  -H "Content-Type: application/json" \
  -d '{"name":"Admin","email":"admin@company.com","password":"Admin123!"}'

TOKEN=$(curl -s -X POST $BASE/api/v1/Auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@company.com","password":"Admin123!"}' \
  | jq -r '.data.token')

curl -s -X POST $BASE/api/v1/Employee \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"name":"Alice","emailAddress":"alice@company.com","position":"Engineer","department":"IT","dob":"1990-05-15"}'
```

## Build & test

```bash
dotnet build WebAppApi.slnx
dotnet test WebAppApi.slnx
```

### Tests included

| Area | Coverage |
|------|----------|
| `AuthServiceTests` | Register success/duplicate/invalid input; login success/wrong password/unknown user |
| `EmployeeServiceTests` | Create success/duplicate; get missing; delete; paged list ordering; update by id |
| `EmployeeMappingProfileTests` | AutoMapper profile validation (`AssertConfigurationIsValid`) & entity/DTO mapping accuracy |
| `UserMappingProfileTests` | AutoMapper profile validation & user registration DTO-to-entity mapping accuracy |

## Design choices

- **AutoMapper Integration** for declarative, feature-scoped entity ↔ DTO mapping profiles (`EmployeeMappingProfile`, `UserMappingProfile`)
- **Result pattern** for expected business outcomes (no exception-driven control flow)
- **FluentValidation** at the API boundary via action filter
- **Repository + Unit of Work** abstractions in Application; EF Core implementations in Infrastructure
- **JWT Bearer** auth with validated issuer/audience/lifetime/signing key
- **Rate limiting** on auth endpoints; CORS; security response headers; HSTS outside Development
- **TreatWarningsAsErrors**, nullable reference types, and strict static analysis project-wide via `Directory.Build.props`
- **API versioning** with `/api/v1/` prefix for future compatibility

## EF Core migrations

```bash
dotnet ef migrations add <Name> \
  --project src/WebAppApi.Infrastructure \
  --startup-project src/WebAppApi.Api \
  --output-dir Persistence/Migrations

dotnet ef database update \
  --project src/WebAppApi.Infrastructure \
  --startup-project src/WebAppApi.Api
```

## Assumptions

- SQL Server / LocalDB is available locally
- Existing database `MyApiDb` is compatible (column `Password` maps to `PasswordHash`; `DOB` maps to `DateOfBirth`)
- Application-layer services (not MediatR) are sufficient for the current Auth + Employee surface area

## Recommended next steps

- CI/CD pipeline (build, test, vulnerability scan, publish)
- Containerization (`Dockerfile` + compose with SQL Server)
- Structured logging (Serilog) and OpenTelemetry
- Integration tests with `WebApplicationFactory`
- Role-based authorization and refresh tokens
- Azure Key Vault (or equivalent) for production secrets

## License

MIT — see [LICENSE](LICENSE).