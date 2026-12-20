# Band Management API

A backend REST API for managing bands, built in **C# / ASP.NET Core** as a project for the course **Tehnologije weba 1**. It provides full CRUD operations for band-related data, protected by a custom JWT authentication system.


## Features

- CRUD operations for band management (bands, and related entities)
- Custom-built JWT authentication and authorization
- Layered monolith architecture with clear separation of concerns
- Database-first approach with Microsoft SQL Server
- Global exception handling middleware with consistent error responses
- Request/response logging middleware
- Structured logging with Serilog

## Tech Stack

| Area            | Technology                                  |
|-----------------|---------------------------------------------|
| Language        | C#                                          |
| Framework       | ASP.NET Core Web API (.NET 8 ) |
| Database        | Microsoft SQL Server (MSSQL)                |
| ORM             | Entity Framework Core (database-first)      |
| Authentication  | Custom JWT implementation                   |
| Logging         | Serilog                                     |
| API docs        | Swagger / OpenAPI                           |

## Architecture

The application is a **layered monolith**: a single deployable unit split into layers, where each layer only depends on the one below it.

```
┌──────────────────────────────┐
│  Presentation (Controllers)  │  HTTP, routing, DTO validation
├──────────────────────────────┤
│  Business Logic (Services)   │  Rules, mapping, orchestration
├──────────────────────────────┤
│  Data Access (Repositories)  │  EF Core queries, persistence
├──────────────────────────────┤
│  Database (MSSQL)            │  Tables, relations, constraints
└──────────────────────────────┘
```

Cross-cutting concerns (authentication, exception handling, logging) are implemented as middleware and services that sit alongside the layers.

### Code-first approach

The database schema was first written in C# as classes. The structure was then applied to the local database with migrations.


## Getting Started

### Setup

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd BandManagement
   ```

2. **Create the database** by running the provided SQL script(s) against your SQL Server instance (e.g. `Database/script.sql`).

3. **Configure the connection string and JWT settings** (see [Configuration](#configuration)).

4. **Restore and run**
   ```bash
   dotnet restore
   dotnet run
   ```

5. Open Swagger at `https://localhost:<port>/swagger`.

## Configuration

Settings live in `appsettings.json`. Do not commit real secrets. Use [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) or environment variables in development and production.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BandManagement;User Id=<user>;Password=<password>;TrustServerCertificate=True"
  },
  "Jwt": {
    "Secret": "<long-random-secret-at-least-32-characters>",
    "Issuer": "BandManagementApi",
    "Audience": "BandManagementClient",
    "ExpiryMinutes": 60
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    }
  }
}

## Authentication

Authentication uses a **custom-made JWT implementation** instead of ASP.NET Core Identity.

**Flow:**

1. The client sends credentials to the login endpoint.
2. The server verifies the user (passwords are stored hashed, never in plain text).
3. On success, the server generates a signed JWT containing the user's identity and role claims, plus an expiry time.
4. The client sends the token on every protected request:
   ```
   Authorization: Bearer <token>
   ```
5. The server validates the signature, issuer, audience and expiry before allowing access to the endpoint.

Protected endpoints return `401 Unauthorized` for a missing or invalid token and `403 Forbidden` when the user lacks the required role.

## API Endpoints

Replace or extend this table with your actual routes.

### Auth

| Method | Endpoint             | Description              | Auth |
|--------|----------------------|--------------------------|------|
| POST   | `/api/auth/register` | Register a new user      | No   |
| POST   | `/api/auth/login`    | Log in and receive a JWT | No   |

### Bands

| Method | Endpoint          | Description         | Auth |
|--------|-------------------|---------------------|------|
| GET    | `/api/bands`      | List all bands      | Yes  |
| GET    | `/api/bands/{id}` | Get a band by ID    | Yes  |
| POST   | `/api/bands`      | Create a band       | Yes  |
| PUT    | `/api/bands/{id}` | Update a band       | Yes  |
| DELETE | `/api/bands/{id}` | Delete a band       | Yes  |

Full request and response schemas are available in Swagger.

## Error Handling

A global **exception handling middleware** catches unhandled exceptions anywhere in the pipeline and converts them into consistent JSON responses, so clients never see stack traces and controllers stay free of try/catch blocks.

Example error response:

```json
{
  "status": 404,
  "message": "Band with ID 12 was not found.",
  "timestamp": "2025-01-01T12:00:00Z"
}
```

| Exception type            | HTTP status |
|---------------------------|-------------|
| Validation errors         | 400         |
| Not found                 | 404         |
| Unauthorized / forbidden  | 401 / 403   |
| Unexpected errors         | 500         |

Every handled exception is also logged with Serilog.

## Logging

Logging is done with **Serilog**, configured at application startup, and writes structured logs to the console and to rolling log files (e.g. `logs/log-<date>.txt`).

A **request logging middleware** records, for each HTTP request:

- HTTP method and path
- Response status code
- Time taken to process the request

Log levels used: `Information` for normal operations, `Warning` for client errors such as validation failures, and `Error` for unhandled exceptions.

## Author

Student project for **Tehnologije weba 1**.

- Name: `<your name>`