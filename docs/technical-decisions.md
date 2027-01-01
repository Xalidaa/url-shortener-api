# Technical Decisions

## 1. Overview

This document records the key technical decisions made during the development of the URL Shortener API.

Each decision includes its rationale to explain why a particular technology or implementation approach was selected.

The document will be updated as the project evolves.

## 2. Technology Stack

| Area                 | Technology            | Reason                                        |
| -------------------- | --------------------- | --------------------------------------------- |
| Programming Language | C#                    | Main development language                     |
| Framework            | ASP.NET Core Web API  | Building HTTP APIs                            |
| Runtime              | .NET 10               | Target framework                              |
| Database             | PostgreSQL            | Relational data storage                       |
| ORM                  | Entity Framework Core | Database access and object-relational mapping |
| Database Provider    | Npgsql                | PostgreSQL integration with EF Core           |
| Testing              | xUnit                 | Automated testing                             |
| Version Control      | Git and GitHub        | Source control and collaboration              |

## 3. Architectural Decisions

### 3.1. Clean Architecture

**Decision:** Organize the application into API, Application, Domain, and Infrastructure projects.

**Rationale:**

Separating responsibilities prevents business logic from becoming tightly coupled to infrastructure concerns.

It also makes the application easier to test, maintain, and extend.

### 3.2. Repository Pattern

**Decision:** Define an `IUrlRepository` interface in the Application project and implement it in the Infrastructure project.

**Rationale:**

The Application layer should not directly depend on Entity Framework Core or PostgreSQL.

The repository abstraction allows application services to work with persistence through an interface and makes it possible to use fake repositories during unit testing.

## 4. Database Decisions

### 4.1. PostgreSQL

**Decision:** Use PostgreSQL as the primary database.

**Rationale:**

PostgreSQL provides relational data storage, constraints, indexes, and transaction support.

These capabilities are suitable for storing URL mappings and their associated click records.

### 4.2. Entity Framework Core

**Decision:** Use Entity Framework Core with the Npgsql provider.

**Rationale:**

EF Core provides an abstraction for database operations and supports migrations, entity relationships, and query composition.

Npgsql provides PostgreSQL integration.

### 4.3. Separate URL and Click Entities

**Decision:** Store URL mappings and click events in separate tables.

**Rationale:**

A URL can have multiple redirect events.

A separate `UrlClicks` table represents this one-to-many relationship and preserves individual click records.

This also provides flexibility for future analytics.

## 5. URL Processing Decisions

### 5.1. URL Validation

**Decision:** Accept only absolute HTTP and HTTPS URLs.

**Rationale:**

The service is designed to shorten web URLs. Restricting accepted schemes prevents unsupported protocols from being treated as valid web destinations.

### 5.2. URL Normalization

**Decision:** Normalize URLs before checking for duplicates.

**Normalization rules:**

- Convert the scheme to lowercase.
- Convert the hostname to lowercase.
- Remove the default HTTP port (80).
- Remove the default HTTPS port (443).
- Represent an empty root path as `/`.
- Preserve non-default ports.
- Preserve query parameters and fragments.
- Preserve meaningful path differences.

**Rationale:**

Different textual representations of the same URL can otherwise produce unnecessary duplicate mappings.

Normalization improves duplicate detection while preserving URL components that may affect the destination.

The original submitted URL is stored separately from the normalized URL.

### 5.3. Short-Code Generation

**Decision:** Generate random Base62 short codes.

**Character set:**

`abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789`

**Code length:** 6 characters.

**Rationale:**

Base62 provides a large combination space using URL-friendly characters.

With six characters, the theoretical number of possible combinations is:

`62^6 = 56,800,235,584`

Random generation also avoids directly exposing sequential database identifiers.

The implementation uses `RandomNumberGenerator` for cryptographically strong random number generation.

### 5.4. Duplicate URL Handling

**Decision:** Check for an existing URL using its normalized representation.

**Rationale:**

If the same normalized URL has already been shortened, the existing short code can be reused instead of creating another mapping.

This reduces unnecessary duplicate records.

### 5.5. Short-Code Collision Handling

**Decision:** Use a unique database index and retry short-code generation when a collision occurs.

**Rationale:**

Random generation does not guarantee that every generated code will be unique.

A database-level unique constraint provides the authoritative protection against duplicate codes, including concurrent requests.

The Application layer retries when the repository reports a short-code collision.

A maximum of three attempts is currently configured.

## 6. Expiration Decisions

### 6.1. Default URL Expiration

**Decision:** Newly created URL mappings receive a default expiration period of five years.

**Rationale:**

Expiration provides a defined lifetime for shortened URLs and allows expired mappings to be handled separately from active mappings.

The expiration timestamp is stored in the `ExpiresAt` property.

## 7. Configuration and Security Decisions

### 7.1. .NET User Secrets

**Decision:** Store the local database connection string using .NET User Secrets.

**Rationale:**

Database credentials should not be stored in source-controlled configuration files.

User Secrets keeps development credentials outside the project repository.

### 7.2. Database-Level Uniqueness

**Decision:** Enforce short-code uniqueness in PostgreSQL through a unique index named `IX_Urls_ShortCode`.

**Rationale:**

Application-level checks alone cannot guarantee uniqueness when multiple requests are processed concurrently.

The database constraint ensures that duplicate short codes cannot be persisted.

## 8. Future Decisions

The following areas will be documented when their implementation details are finalized:

- Redirect status codes and redirect behavior.
- Click tracking implementation.
- Handling unknown and expired short codes.
- API error response format.
- API endpoint design.
- Deployment and production configuration.
- Additional security measures.

## 9. Document Maintenance

This document should be updated whenever a significant architectural or technical decision is made or an existing decision changes.

Implementation details should reflect the actual project rather than assumptions about planned features.

**Current stage:** Phase 3 — Core URL Shortening Logic.
