# Database Design

## 1. Overview

The URL Shortener API uses PostgreSQL as its relational database management system.

The database is responsible for storing URL mappings and tracking redirect activity.

**Database name:** `UrlShortenerDb`

## 2. Database Management

- **Database:** PostgreSQL
- **Database Administration Tool:** pgAdmin
- **ORM:** Entity Framework Core
- **Provider:** Npgsql

## 3. Planned Database Entities

### URLs

Stores information about shortened URLs.

Planned attributes:

- `Id`
- `OriginalUrl`
- `NormalizedUrl`
- `ShortCode`
- `CreatedAt`
- `ExpiresAt`

### URL Clicks

Stores information about redirect events.

Planned attributes:

- `Id`
- `UrlId`
- `ClickedAt`

## 4. Entity Relationships

One URL can have multiple click records.

Relationship:

`Url (1) → (Many) UrlClicks`

## 5. Implementation Status

- [x] Database name and technology selected.
- [x] PostgreSQL database created and verified.
- [x] Entity classes implemented (`Url`, `UrlClick`).
- [x] Entity relationships configured using Fluent API.
- [x] Primary and foreign key constraints configured.
- [x] Unique index created for `ShortCode`.
- [x] Index created for `NormalizedUrl`.
- [x] Entity Framework Core configured.
- [x] Npgsql provider configured.
- [x] Connection string stored using .NET User Secrets.
- [x] `UrlShortenerDbContext` implemented.
- [x] DbContext registered in dependency injection.
- [x] Database connectivity tested successfully.
- [x] Initial migration created and applied.
- [x] Database tables verified in pgAdmin.

**Current stage:** Database integration completed.

_Note: The entities and attributes listed above represent the planned database schema. The entity classes and database tables have not yet been implemented._

## 6. Connection String Configuration

The application uses **.NET User Secrets** to store the database connection string during local development.

This approach keeps sensitive credentials outside the project directory and prevents them from being committed to Git.

### Configuration Details

- **Configuration method:** .NET User Secrets
- **Connection string key:** `ConnectionStrings:DefaultConnection`
- **Secret storage:** Outside the project repository
- **Environment:** Development

### Setup Commands

Initialize User Secrets:

```bash
dotnet user-secrets init
```

Set the database connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=UrlShortenerDb;Username=YOUR_USERNAME;Password=YOUR_PASSWORD"
```

### Implementation Status

- [x] User Secrets initialized.
- [x] Database connection string added to User Secrets.
- [x] Application configured to read the connection string.
- [x] Database connection tested successfully.
