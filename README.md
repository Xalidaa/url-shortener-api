# URL Shortener API

A URL Shortener REST API built with **C#**, **ASP.NET Core**, and **PostgreSQL**. The project explores backend development concepts, RESTful API design, database integration, Clean Architecture, and system design fundamentals.

## Tech Stack

- **Language:** C#
- **Framework:** ASP.NET Core Web API (.NET 10)
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **Database Provider:** Npgsql
- **Architecture:** Clean Architecture
- **Testing:** xUnit
- **Version Control:** Git and GitHub

## Project Structure

The solution follows a layered architecture:

```text
UrlShortener/
│
├── UrlShortener.API/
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
│
├── docs/
├── .gitignore
├── README.md
└── UrlShortener.sln
```

- **API:** Handles HTTP requests and responses.
- **Application:** Contains application logic, services, interfaces, and use cases.
- **Domain:** Contains core business entities and rules.
- **Infrastructure:** Handles external concerns such as database access and repository implementations.
- **Tests:** Contains unit tests for application components.
- **docs:** Contains project documentation and technical decisions.

## Tech Stack and Design Decisions

- PostgreSQL is used for persistent data storage.
- Entity Framework Core handles database operations.
- The Npgsql provider connects EF Core to PostgreSQL.
- Short codes are generated using a random Base62 alphabet.
- URL normalization is used to identify duplicate URLs.
- Individual URL clicks are stored separately from URL records.
- Repository interfaces are defined in the Application layer and implemented in Infrastructure.

## Planned Features

- Generate unique short codes for long URLs.
- Redirect users from short URLs to their original destinations.
- Store URL mappings in PostgreSQL.
- Track individual URL clicks.
- Handle expired and invalid URLs.
- Validate and normalize submitted URLs.
- Prevent duplicate URL mappings.
- Handle short-code collisions.

## Development Progress

### Phase 1 — Initial Setup

- [x] Create the solution and project structure.
- [x] Configure .NET 10.
- [x] Add project references.
- [x] Install Entity Framework Core and Npgsql.
- [x] Configure NuGet dependencies.
- [x] Verify that the solution builds successfully.
- [x] Configure Git and `.gitignore`.

### Phase 2 — Database Integration

- [x] Create PostgreSQL database.
- [x] Install and configure Entity Framework Core.
- [x] Configure PostgreSQL provider (Npgsql).
- [x] Configure connection string using .NET User Secrets.
- [x] Create `UrlShortenerDbContext`.
- [x] Register DbContext in dependency injection.
- [x] Verify PostgreSQL database connectivity.
- [x] Implement `Url` and `UrlClick` entities.
- [x] Configure entity relationships.
- [x] Create and apply initial migration.

### Phase 3 — Core URL Shortening Logic

- [x] Implement URL validation.
- [x] Implement URL normalization.
- [x] Implement random Base62 short-code generation.
- [x] Create `IUrlRepository` abstraction.
- [x] Implement `UrlRepository` using EF Core.
- [x] Register repository in dependency injection.
- [x] Implement URL creation service.
- [x] Implement duplicate URL detection.
- [x] Configure URL expiration.
- [x] Implement short-code collision handling with retry logic.
- [ ] Test collision handling and retry limits.
- [ ] Implement short URL redirection.
- [ ] Record individual URL clicks.
- [ ] Handle unknown and expired short URLs.

### Phase 4 — API Endpoints

- [ ] Implement URL creation endpoint.
- [ ] Implement redirection endpoint.
- [ ] Define request and response models.
- [ ] Configure appropriate HTTP status codes.
- [ ] Test API endpoints.

### Phase 5 — Error Handling and Refinement

- [ ] Implement centralized exception handling.
- [ ] Improve validation and error responses.
- [ ] Add additional unit and integration tests.
- [ ] Review performance and database queries.
- [ ] Refine application structure.

### Phase 6 — Documentation and Deployment

- [ ] Complete technical documentation.
- [ ] Document API endpoints.
- [ ] Configure production environment.
- [ ] Deploy the application.
- [ ] Verify deployed functionality.

## Getting Started

### Prerequisites

- .NET 10 SDK
- PostgreSQL
- Git

### Clone the Repository

```bash
git clone <repository-url>
cd <repository-folder>
```

### Restore Dependencies

```bash
dotnet restore
```

### Build the Solution

```bash
dotnet build
```

### Database Configuration

The application uses .NET User Secrets for local database credentials.

Configure your connection string using:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING"
```

Never commit database passwords or other sensitive credentials to GitHub.

## Project Status

**Current phase:** Phase 3 — Core URL Shortening Logic.

The initial solution setup and database integration are complete. URL validation, normalization, Base62 generation, repository implementation, and URL creation logic have been developed. Collision-handling tests and redirect functionality are the next steps.
