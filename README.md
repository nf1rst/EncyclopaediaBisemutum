# Band Management API

A backend REST API for managing bands, built in **C# / ASP.NET Core** as a project for the course **Tehnologije weba 1**. It provides full CRUD operations for band-related data, protected by a custom JWT authentication system.

## Features

- CRUD operations for band management (bands, and related entities)
- Custom-built JWT authentication and authorization
- Layered monolith architecture with clear separation of concerns
- Code-first approach with Microsoft SQL Server
- Global exception handling middleware with consistent error responses
- Request/response logging middleware
- Structured logging with Serilog
- Validators

## Tech Stack

| Area            | Technology                                  |
|-----------------|---------------------------------------------|
| Language        | C#                                          |
| Framework       | ASP.NET Core Web API (.NET 8 ) |
| Database        | Microsoft SQL Server (MSSQL)                |
| ORM             | Entity Framework Core (code-first)      |
| Authentication  | Custom JWT implementation                   |
| Logging         | Serilog                                     |
| API docs        | Swagger / OpenAPI                           |

## Architecture

The application is a **layered monolith**: a single deployable unit split into layers, where each layer only depends on the one below it.

```
HeavyArchives/
├── HeavyArchives.API/
│   ├── Controllers/
│   ├── Extensions/
│   ├── Logs/
│   └── Middleware/
├── HeavyArchives.Application/
│   ├── DTOs/
│   ├── Exceptions/
│   ├── Extensions/
│   ├── Interfaces/
│   ├── Mapping/
│   ├── Options/
│   ├── Services/
│   └── Validators/
├── HeavyArchives.DAL/
│   ├── Data/
│   ├── Extensions/
│   ├── Migrations/
│   └── Repositories/
└── HeavyArchives.Domain/
    ├── Entities/
    └── Interfaces/
```

### Code-first approach

The database schema was first written in C# as classes. The structure was then applied to the local database with EF migrations. 

## Getting Started

### Setup

**1. Configure the connection string**

To connect to a local MSSQL database, create a .env file that will have the same structure as the .env.example, but change the values for password and user to fit your local machine configuration.

**2. Set the HeavyArchives.API as the startup project**

**3. Start the application**

The migrations will automatically be applied upon starting. The project already comes with created migrations - if something was changed, create a new migrations by running `dotnet ef mirgations add <Migration-name> --project HeavyArchives.DAL --startup-project HeavyArchives.API` from the root directory.

## Authentication

Authentication uses a **custom-made JWT implementation** instead of ASP.NET Core Identity.

**Flow:**

1. The client sends credentials to the login endpoint.
2. The server verifies the user (passwords are stored hashed, never in plain text).
3. On success, the server generates a signed JWT containing the user's identity and role claims, plus an expiry time.
4. The client sends the token on every protected request:
```text
curl -X 'GET' \
  'http://localhost:5011/api/Concert' \
  -H 'accept: */*' \
  -H 'Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxIiwiZW1haWwiOiJuaW5hIiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiVXNlciIsImZhdm9yaXRlQmFuZCI6IlJhbW1zdGVpbiIsImV4cCI6MTc5Nzc4MTEyNSwiaXNzIjoiaHR0cDovL2xvY2FsaG9zdDo1MDExIiwiYXVkIjoiaHR0cDovL2xvY2FsaG9zdDo1MDExIn0.IzZvQDS98rQhOkJHPnglEJAIoCQjpjBOBfAcOYddOFM'

Decoded payload:
{
  "sub": "1",
  "email": "nina",
  "http://schemas.microsoft.com/ws/2008/06/identity/claims/role": "User",
  "favoriteBand": "Rammstein",
  "exp": 1797781125,
  "iss": "http://localhost:5011",
  "aud": "http://localhost:5011"
}

```

5. The server validates the signature, issuer, audience and expiry before allowing access to the endpoint.

Protected endpoints return `401 Unauthorized` for a missing or invalid token and `403 Forbidden` when the user lacks the required role.

# API Controllers

### AdminController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/Admin` | Gets all users. | Admin |
| GET | `api/Admin/{id:int}` | Gets a user by ID. | Admin |
| GET | `api/Admin/{username}` | Gets a user by username. | Admin |
| POST | `api/Admin` | Creates an admin user. | Admin |
| DELETE | `api/Admin` | Deletes a user by ID. | Admin |
| PATCH | `api/Admin/promote/{username}` | Promotes a user to admin by username. | Admin |

### AlbumController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/Album` | Gets all albums. | None |
| POST | `api/Album` | Creates a new album. | None |
| GET | `api/Album/{id}` | Gets an album by ID. | None |
| GET | `api/Album/GetAlbumsByBand` | Gets albums by band name. | None |
| GET | `api/Album/Year` | Gets albums by year. | None |
| GET | `api/Album/ByType` | Gets albums by type. | None |
| GET | `api/Album/Name` | Gets an album by name. | None |
| DELETE | `api/Album` | Deletes an album by ID. | None |
| PUT | `api/Album` | Updates an album by ID. | None |

### AuthController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| POST | `register` | Registers a new user. | None |
| POST | `login` | Logs in a user and returns auth tokens. | None |
| POST | `refresh` | Refreshes the access token. | None |
| POST | `logout` | Revokes the refresh token. | None |
| PUT | `updatePassword/{accessToken}` | Changes a user's password. | None |

### BandController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/Band` | Gets all bands. | None |
| GET | `api/Band/byName` | Gets a band by name. | None |
| GET | `api/Band/{id}` | Gets a band by ID. | None |
| GET | `api/Band/byCountry` | Gets bands by country name. | None |
| GET | `api/Band/Genre` | Gets bands by genre name. | None |
| GET | `api/Band/Active` | Gets active bands. | None |
| POST | `api/Band` | Creates a new band. | None |
| PUT | `api/Band/AddMember` | Adds a member to a band. | None |
| PUT | `api/Band/RemoveMember` | Removes a member from a band. | None |
| PUT | `api/Band/AddGenre` | Adds a genre to a band. | None |
| PUT | `api/Band/RemoveGenre` | Removes a genre from a band. | None |
| PUT | `api/Band/AddTheme` | Adds a theme to a band. | None |
| PUT | `api/Band/RemoveTheme` | Removes a theme from a band. | None |
| PUT | `api/Band/UpdateBand` | Updates a band by ID. | None |
| DELETE | `api/Band` | Deletes a band by ID. | None |
| GET | `api/Band/bands/{personId}` | Gets bands for a person by person ID. | None |

### BandMemberStatusController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/BandMemberStatus` | Gets all band member statuses. | Admin |
| POST | `api/BandMemberStatus` | Creates a band member status. | Admin |
| DELETE | `api/BandMemberStatus` | Deletes a band member status by ID. | Admin |

### BASEController

No HTTP endpoints are defined on `BASEController<T>` (abstract base controller providing `LogInfo`).

### CityController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/City` | Gets all cities. | None |
| GET | `api/City/{id:int}` | Gets a city by ID. | None |
| GET | `api/City/{name}` | Gets a city by name. | None |
| GET | `api/City/country/{coutnryName}` | Gets cities by country name. | None |
| POST | `api/City` | Creates a new city. | None |
| DELETE | `api/City` | Deletes a city by ID. | None |
| PUT | `api/City` | Updates a city by ID. | None |

### ConcertController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/Concert` | Gets all concerts. | Authenticated (any role) |
| PATCH | `api/Concert/{concertId}/tickets` | Purchases/sells a ticket for a concert. | Authenticated (any role) |
| GET | `api/Concert/Tour/{tourName}` | Gets concerts for a tour. | Authenticated (any role) |
| GET | `api/Concert/Country/{countryName}` | Gets concerts for a country. | Authenticated (any role) |
| GET | `api/Concert/City/{cityName}` | Gets concerts for a city. | Authenticated (any role) |
| GET | `api/Concert/{id:int}` | Gets a concert by ID. | Authenticated (any role) |
| POST | `api/Concert` | Creates a new concert. | Authenticated (any role) |
| PUT | `api/Concert` | Updates a concert by ID. | Authenticated (any role) |
| DELETE | `api/Concert` | Deletes a concert by ID. | Authenticated (any role) |

### ContactController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| POST | `api/Contact` | Creates contact info for a band. | None |
| GET | `api/Contact` | Gets contact info for a band. | None |
| PUT | `api/Contact` | Updates contact info for a band. | None |

### CountryController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/Country` | Gets all countries. | None |
| GET | `api/Country/{id}` | Gets a country by ID. | None |
| GET | `api/Country/Name` | Gets a country by name. | None |
| POST | `api/Country` | Creates a new country. | None |
| PUT | `api/Country` | Updates a country by ID. | None |
| DELETE | `api/Country` | Deletes a country by ID. | None |

### GenreController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/Genre` | Gets all genres. | None |
| GET | `api/Genre/{id}` | Gets a genre by ID. | None |
| GET | `api/Genre/ByName` | Gets a genre by name. | None |
| GET | `api/Genre/forBand` | Gets genres for a specific band. | None |
| POST | `api/Genre` | Creates a new genre. | None |
| DELETE | `api/Genre` | Deletes a genre by ID. | None |
| PUT | `api/Genre` | Updates a genre by

### LabelController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/Label` | Gets all labels. | None |
| GET | `api/Label/{id}` | Gets a label by ID. | None |
| GET | `api/Label/Name` | Gets a label by name. | None |
| GET | `api/Label/ByTheme` | Gets labels with details by theme name. | None |
| GET | `api/Label/ForBand` | Gets labels for a band. | None |
| GET | `api/Label/Active` | Gets active labels. | None |
| POST | `api/Label` | Creates a new label. | None |
| DELETE | `api/Label` | Deletes a label by ID. | None |
| PUT | `api/Label` | Updates a label by ID. | None |
| PUT | `api/Label/AddBand` | Adds a band to a label. | None |
| PUT | `api/Label/RemoveBand` | Removes a band from a label. | None |
| PUT | `api/Label/AddTheme` | Adds a theme to a label. | None |
| PUT | `api/Label/RemoveTheme` | Removes a theme from a label. | None |

### PersonController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/Person` | Gets all people. | None |
| GET | `api/Person/ByBand` | Gets people by band name. | None |
| GET | `api/Person/Alive` | Gets living people. | None |
| GET | `api/Person/Deceased` | Gets deceased people. | None |
| GET | `api/Person/ByCountry` | Gets people by country name. | None |
| PUT | `api/Person/UpdatePerson` | Updates a person by ID. | None |
| POST | `api/Person` | Creates a new person. | None |
| DELETE | `api/Person` | Deletes a person by ID. | None |

### ThemeController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/Theme` | Gets all themes. | None |
| GET | `api/Theme/{id}` | Gets a theme by ID. | None |
| GET | `api/Theme/Name` | Gets a theme by name. | None |
| GET | `api/Theme/forBand` | Gets themes for a band. | None |
| GET | `api/Theme/forLabel` | Gets themes for a label. | None |
| POST | `api/Theme` | Creates a new theme. | None |
| DELETE | `api/Theme` | Deletes a theme by ID. | None |
| PUT | `api/Theme` | Updates a theme by ID. | None |

### TourController

| Method | Endpoint | Description | Authentication Role |
| :--- | :--- | :--- | :--- |
| GET | `api/Tour` | Gets all tours. | Admin |
| GET | `{manager}` | Gets tours by manager. | Admin |
| GET | `api/Tour/{name}` | Gets a tour by name. | Admin |
| DELETE | `api/Tour` | Deletes a tour by ID. | Admin |
| POST | `api/Tour` | Creates a new tour. | Admin |
| PUT | `api/Tour` | Updates a tour by ID. | Admin |
| PATCH | `api/Tour/{tourId}/concerts/add` | Adds a concert to a tour. | Admin |
| PATCH | `api/Tour/{tourId}/concerts/remove` | Removes a concert from a tour. | Admin |
| PATCH | `api/Tour/{tourId}/supportBand/add` | Adds a support band to a tour. | Admin |
| PATCH | `api/Tour/{tourId}/supportBand/remove` | Removes a support band from a tour. | Admin |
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

Every handled exception is also logged with Serilog.

## Logging

Logging is done with **Serilog**, configured at application startup, and writes structured logs to the console and to rolling log files (e.g. `logs/log-<date>.txt`). The Logs directory is in .gitignore 

A **request logging middleware** records, for each HTTP request:

- HTTP method and path
- Response status code
- Time taken to process the request

Log levels used: `Information` for normal operations, `Warning` for client errors such as validation failures, and `Error` for unhandled exceptions.

## Author

Student project for **Tehnologije weba 1**.

- Name: `Nina Firšt`