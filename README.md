# URL Shortener API

A URL Shortener REST API built with **C#**, **ASP.NET Core**, and **PostgreSQL**. The project aims to explore backend development concepts, RESTful API design, database integration, and system design fundamentals.

## Tech Stack

- **Language:** C#
- **Framework:** ASP.NET Core Web API (.NET 10)
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **Database Provider:** Npgsql
- **Architecture:** Clean Architecture

## Project Structure

The solution follows a layered architecture:

```text
UrlShortener/
│
├── UrlShortener.API/
├── UrlShortener.Application/
├── UrlShortener.Domain/
├── UrlShortener.Infrastructure/
│
└── UrlShortener.sln
```

- **API:** Handles HTTP requests and responses.
- **Application:** Contains application logic and use cases.
- **Domain:** Contains core business entities and rules.
- **Infrastructure:** Handles external concerns such as database access.

## Planned Features

- Generate unique short codes for long URLs.
- Redirect users from short URLs to their original destinations.
- Store URL mappings in PostgreSQL.
- Track URL click statistics.
- Handle expired and invalid URLs.
- Validate submitted URLs.

## Development Progress

### Phase 1 — Initial Setup

- [x] Create the solution and project structure.
- [x] Configure .NET 10.
- [x] Add project references.
- [x] Install Entity Framework Core and Npgsql.
- [x] Configure NuGet dependencies.
- [x] Verify that the solution builds successfully.

### Phase 2: Database Integration

- [x] Create PostgreSQL database.
- [x] Install and configure Entity Framework Core.
- [x] Configure PostgreSQL provider (Npgsql).
- [x] Configure connection string using .NET User Secrets.
- [x] Create `UrlShortenerDbContext`.
- [x] Register DbContext in dependency injection.
- [x] Verify PostgreSQL database connectivity.
- [x] Implement database entities.
- [x] Configure entity relationships.
- [x] Create and apply initial migration.

_Further phases will be documented as development progresses._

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

Database configuration and application execution instructions will be added once the database integration phase is complete.

## Project Status

Currently in the initial setup phase. Database integration and API implementation are upcoming.
