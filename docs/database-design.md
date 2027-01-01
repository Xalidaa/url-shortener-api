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

## 3. Database Entities

### URLs

Stores information about shortened URLs.

Attributes:

- `Id` — Unique identifier (Guid).
- `OriginalUrl` — Original submitted URL.
- `NormalizedUrl` — Normalized URL used for duplicate detection.
- `ShortCode` — Unique six-character Base62 code.
- `CreatedAt` — UTC timestamp indicating when the URL was created.
- `ExpiresAt` — Optional expiration timestamp.

### URL Clicks

Stores information about redirect events.

Attributes:

- `Id` — Unique identifier (Guid).
- `UrlId` — Foreign key referencing the associated URL.
- `ClickedAt` — UTC timestamp indicating when the redirect occurred.

## 4. Entity Relationships

One URL can have multiple click records.

Relationship:

`Url (1) → (Many) UrlClicks`

The relationship is configured using Entity Framework Core Fluent API.

- Each `UrlClick` belongs to one `Url`.
- Each `Url` can have multiple `UrlClick` records.
- The foreign key is `UrlClick.UrlId`.
- Cascade delete is configured for the relationship.

## 5. Database Constraints and Indexes

The following constraints and indexes are configured:

| Entity   | Property      | Configuration                                                  |
| -------- | ------------- | -------------------------------------------------------------- |
| Url      | Id            | Primary key                                                    |
| Url      | OriginalUrl   | Required                                                       |
| Url      | NormalizedUrl | Required, indexed                                              |
| Url      | ShortCode     | Required, maximum length 6, unique index (`IX_Urls_ShortCode`) |
| UrlClick | Id            | Primary key                                                    |
| UrlClick | UrlId         | Foreign key, required                                          |
| UrlClick | UrlId         | Cascade delete relationship                                    |

### Index Details

**ShortCode index:**

- Index name: `IX_Urls_ShortCode`
- Unique: Yes
- Purpose: Prevents duplicate short codes from being stored in the database.

**NormalizedUrl index:**

- Unique: No
- Purpose: Improves lookup performance during duplicate URL detection.

## 6. Implementation Status

- [x] Database name and technology selected.
- [x] PostgreSQL database created and verified.
- [x] Entity classes implemented (`Url`, `UrlClick`).
- [x] Entity relationships configured using Fluent API.
- [x] Primary and foreign key constraints configured.
- [x] Unique index created for `ShortCode`.
- [x] Explicitly name the unique index as `IX_Urls_ShortCode`.
- [x] Index created for `NormalizedUrl`.
- [x] Entity Framework Core configured.
- [x] Npgsql provider configured.
- [x] Connection string stored using .NET User Secrets.
- [x] `UrlShortenerDbContext` implemented.
- [x] DbContext registered in dependency injection.
- [x] Database connectivity tested successfully.
- [x] Initial migration created and applied.
- [x] Database tables verified in pgAdmin.
- [x] Migration applied to update the ShortCode index name.

**Current stage:** Database integration completed.

## 7. Connection String Configuration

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

## 8. Database Migration

Entity Framework Core migrations are used to manage database schema changes.

The initial migration was created and applied successfully.

**Initial migration:** `20261229205425_InitialCreate`

A subsequent migration was applied to update the ShortCode unique index name to `IX_Urls_ShortCode`.

The database was verified in pgAdmin, where the following tables were confirmed:

- `Urls`
- `UrlClicks`
- `__EFMigrationsHistory`

Future schema changes will be managed through additional migrations.
