# Application Architecture

## 1. Overview

The URL Shortener API follows the **Clean Architecture** approach.

The main goal is to separate business logic from infrastructure concerns, making the application easier to maintain, test, and extend.

The solution is organized into four main projects:

- `UrlShortener.API`
- `UrlShortener.Application`
- `UrlShortener.Domain`
- `UrlShortener.Infrastructure`

The solution also contains a separate test project:

- `UrlShortener.Tests`

## 2. Solution Structure

```text
UrlShortener/
│
├── UrlShortener.API/
│   ├── Controllers/
│   ├── Properties/
│   └── Program.cs
│
├── UrlShortener.Application/
│   ├── Exceptions/
│   ├── Interfaces/
│   ├── Services/
│   └── Validators/
│
├── UrlShortener.Domain/
│   └── Entities/
│
├── UrlShortener.Infrastructure/
│   ├── Data/
│   └── Repositories/
│
├── UrlShortener.Tests/
│   ├── Services/
│   └── Validators/
│
├── docs/
│
├── .gitignore
├── README.md
└── UrlShortener.sln
```

_Note: The structure may evolve as new features are implemented._

## 3. Project Responsibilities

### 3.1. UrlShortener.API

The API project is the application's entry point.

Responsibilities:

- Expose HTTP endpoints.
- Receive and process HTTP requests.
- Register application services and dependencies.
- Configure middleware and application settings.
- Return appropriate HTTP responses.

### 3.2. UrlShortener.Application

The Application project contains the application's use cases and business workflows.

Responsibilities:

- Coordinate URL creation.
- Validate submitted URLs.
- Normalize URLs for duplicate detection.
- Generate short codes.
- Handle duplicate URL detection.
- Coordinate short-code collision retries.
- Define repository interfaces.
- Define application-level exceptions.

This layer depends on the Domain project but does not depend on infrastructure-specific implementations.

### 3.3. UrlShortener.Domain

The Domain project contains the core business entities.

Responsibilities:

- Define the application's domain entities.
- Represent URL mappings and redirect activity.
- Maintain domain relationships.

Current entities:

- `Url`
- `UrlClick`

The Domain layer does not depend on the other application projects.

### 3.4. UrlShortener.Infrastructure

The Infrastructure project contains implementations of external technical concerns.

Responsibilities:

- Configure Entity Framework Core.
- Provide PostgreSQL database connectivity through Npgsql.
- Implement repository interfaces.
- Handle database persistence.
- Translate database-specific exceptions into application-level exceptions where appropriate.

Current components:

- `UrlShortenerDbContext`
- `UrlRepository`

### 3.5. UrlShortener.Tests

The Tests project contains automated tests.

Responsibilities:

- Verify URL validation.
- Verify URL normalization.
- Verify short-code generation.
- Test application service behavior.
- Verify collision-handling behavior.

The project uses xUnit.

## 4. Project Dependencies

The intended project dependency structure is:

```text
UrlShortener.API
    ├── UrlShortener.Application
    └── UrlShortener.Infrastructure

UrlShortener.Application
    └── UrlShortener.Domain

UrlShortener.Infrastructure
    ├── UrlShortener.Application
    └── UrlShortener.Domain

UrlShortener.Tests
    └── Projects being tested
```

The Application layer defines abstractions, while Infrastructure provides their implementations.

For example, `IUrlRepository` is defined in the Application project and implemented by `UrlRepository` in the Infrastructure project.

This keeps application logic independent of the database provider.

## 5. Request Flow

The planned URL creation workflow follows this sequence:

1. The client sends a URL creation request to the API.
2. The API passes the request to the Application layer.
3. The Application layer validates the submitted URL.
4. The URL is normalized.
5. The repository checks whether the normalized URL already exists.
6. If a matching URL exists, its existing short code is returned.
7. Otherwise, a new Base62 short code is generated.
8. The new URL mapping is persisted through the repository.
9. If a short-code collision occurs, the application retries with another generated code.
10. The complete shortened URL is returned to the client.

Redirect handling and click tracking will be documented here once implemented.

## 6. Architectural Principles

The project follows these principles:

- **Separation of concerns:** Each project has a clearly defined responsibility.
- **Dependency inversion:** Application logic depends on abstractions rather than infrastructure implementations.
- **Testability:** Business workflows can be tested independently using repository test doubles.
- **Maintainability:** Changes to infrastructure should have minimal impact on business logic.
- **Single responsibility:** Components should have focused responsibilities.

## 7. Implementation Status

- [x] Solution divided into separate projects.
- [x] Domain entities created.
- [x] Application services implemented for core URL logic.
- [x] Repository abstraction defined.
- [x] Repository implementation created.
- [x] Dependency injection configured.
- [x] Database integration implemented.
- [ ] API endpoints implemented.
- [ ] Redirect workflow implemented.
- [ ] Click tracking implemented.
- [ ] Complete API request flow tested.

**Current stage:** Phase 3 — Core URL Shortening Logic.
