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
- [ ] Entity classes implemented.
- [ ] DbContext configured.
- [ ] Database migrations created and applied.

_Note: The entities and attributes above describe the planned schema. They have not yet been implemented._
