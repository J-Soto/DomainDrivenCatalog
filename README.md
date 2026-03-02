# 📦 DomainDrivenCatalog

> Clean Architecture Product Catalog built with **.NET 8**, **DDD**, **CQRS**, **EF Core** and **Blazor Server**.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![License](https://img.shields.io/badge/license-MIT-green)

---

## 🏗️ Architecture

```
DomainDrivenCatalog/
├── src/
│   ├── Domain/             ← Entities, Value Objects, Domain Events (zero dependencies)
│   ├── Application/        ← CQRS Commands/Queries, MediatR Pipeline Behaviors
│   ├── Infrastructure/     ← EF Core, Repositories, DB Interceptors
│   └── Web/                ← Blazor Server UI
└── tests/
    └── Tests/              ← xUnit + Moq + FluentAssertions
```

### Dependency Flow

```
Web → Application → Domain
Web → Infrastructure → Application → Domain
Tests → Domain, Application, Infrastructure
```

---

## ✨ Key Features

### Domain Layer

- **Value Objects** — `Money` (non-negative, operator overloads `+` `-` `>` `<`) and `Sku` (normalization: Trim, ToUpper, `O`→`0`, regex validation)
- **Aggregate Root** — `Product` with private constructor, static `Create()` factory, domain event publishing
- **Rollback-safe mutations** — `UpdatePrice()` saves previous state and restores it if validation fails
- **Domain Events** — `ProductCreated` raised on aggregate creation

### Application Layer (CQRS + MediatR)

- **Pipeline Behaviors:**
  - `LoggingBehavior` — Stopwatch-based entry/exit/duration logging
  - `ValidationBehavior` — FluentValidation with automatic `IValidator<T>` discovery
  - `CachingBehavior` — `IMemoryCache` + `SemaphoreSlim` to prevent Cache Stampede
- **Idempotency** — `CreateProductCommandHandler` tracks `RequestId` via `ConcurrentDictionary`
- **Strict CQRS** — Commands return `Guid`, Queries return DTOs with cache metadata

### Infrastructure Layer

- **EF Core Config** — `HasConversion` for `Sku`, `OwnsOne` for `Money`, `HasPrecision(18,4)`, unique SKU index
- **SlowQueryInterceptor** — `DbCommandInterceptor` that warns on queries > 500ms (N+1 detection)
- **Repository Split** — `IProductReadRepository` (AsNoTracking + DTO projection) / `IProductWriteRepository` (CRUD)

### Blazor Presentation

- **Create Product Form** — `EditForm` with custom FluentValidation integration
- **Async SKU validation** — `@onblur` ping to backend to check existence
- **Cache Indicator** — Product list shows `⚡ From Cache` / `🔄 Fresh from DB` + elapsed ms
- **CustomErrorBoundary** — `DomainException` → friendly message; other errors → Retry button
- **Premium dark UI** — Glassmorphism, Inter font, micro-animations

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB (included with Visual Studio) or any SQL Server instance

### Build & Test

```powershell
# Clone & build
cd DomainDrivenCatalog
dotnet build

# Run all 14 tests
dotnet test --verbosity normal
```

### Run the App

```powershell
# 1. Create the database (EF Core migrations)
dotnet ef migrations add InitialCreate \
  --project src/DomainDrivenCatalog.Infrastructure \
  --startup-project src/DomainDrivenCatalog.Web

dotnet ef database update \
  --startup-project src/DomainDrivenCatalog.Web

# 2. Launch the Blazor Server app
dotnet run --project src/DomainDrivenCatalog.Web
```

The app will be available at `https://localhost:5001`.

### Connection String

Default in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DomainDrivenCatalogDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

Update this if you're using a different SQL Server instance.

---

## 🧪 Tests

| Test Class | Tests | What It Verifies |
|---|---|---|
| `MoneyTests` | 6 | Sum, subtraction, negatives, currency mismatch, equality |
| `ProductTests` | 5 | `UpdatePrice` rollback guarantee, factory validation, domain events, stock |
| `CreateProductCommandHandlerTests` | 3 | Repository failure propagation (AddAsync, SaveChanges), success path |

---

## 📐 Tech Stack

| Layer | Technologies |
|---|---|
| **Domain** | Pure C#, MediatR.Contracts |
| **Application** | MediatR 12, FluentValidation 11, Microsoft.Extensions.Caching.Memory |
| **Infrastructure** | EF Core 8 (SQL Server) |
| **Presentation** | Blazor Server (.NET 8) |
| **Testing** | xUnit, Moq, FluentAssertions |

---

## 📄 License

MIT
