# Blazor WebAssembly + ASP.NET Core Web API

A small full-stack .NET 8 application built to learn how a Blazor WebAssembly client and an ASP.NET Core Web API fit together. It covers layered request handling, shared DTO contracts, validation on both sides, JWT authentication, and EF Core persistence.

## Overview

The solution has three production projects and one test project:

- **`webapi`**: an ASP.NET Core Web API. It exposes a public endpoint, a login endpoint that issues JWTs, and a protected endpoint that applies a domain rule.
- **`blazorwasm`**: a Blazor WebAssembly client. It logs in, holds the token in memory, and calls the protected endpoint through a typed API client.
- **`Shared.Contracts`**: request and response DTOs (with Data Annotations) referenced by both sides, so validation rules are defined once.
- **`tests/webapi.Tests`**: xUnit tests that boot the real API in memory with `WebApplicationFactory`.

It is a learning and reference project, not a production system. See [Limitations](#limitations).

## Features

- **JWT bearer authentication.** `POST /api/auth/login` verifies credentials against the database and returns a signed HS256 token. It carries the user's name and stored role, expires after 60 minutes, and is checked for issuer, audience, lifetime and signature.
- **Password storage.** PBKDF2-HMAC-SHA256 with a per-user random 16-byte salt and 100,000 iterations, verified with a constant-time comparison.
- **Persistence.** EF Core with SQLite. Migrations are applied on startup, and a demo account is seeded when the user table is empty.
- **Validation in two places.** The same `[Required]` and `[StringLength]` attributes drive Blazor's `EditForm` validation and the API's automatic `400` responses.
- **Consistent error responses.** A middleware maps failed logins to `401`, domain rule violations to `409`, and unexpected exceptions to a logged `500`. Every error uses a single `{ type, title, detail }` JSON shape.
- **Typed API client.** The client converts error responses into a single `ApiException`. A `DelegatingHandler` attaches the bearer token to outgoing requests.
- **Swagger UI** in Development, with bearer-token support.

## Architecture

```mermaid
flowchart LR
    subgraph Browser
        UI[Razor pages<br/>Login, Greet] --> Client[HelloApiClient]
        Client --> Handler[AuthMessageHandler<br/>adds Bearer token]
        UI --> State[AuthState<br/>in-memory token]
        Handler --> State
    end

    Handler -- HTTP/JSON --> MW

    subgraph webapi
        MW[ExceptionHandlingMiddleware] --> AuthN[JWT bearer<br/>authentication]
        AuthN --> Ctrl[Controllers]
        Ctrl --> Svc[Application services<br/>AuthService, HelloService]
        Svc --> Domain[Domain<br/>User, UserRole, DomainException]
        Svc --> Db[(AppDbContext<br/>SQLite)]
    end

    Contracts[[Shared.Contracts DTOs]] -.-> UI
    Contracts -.-> Ctrl
```

The API is split into layers:

- **Controllers** handle HTTP concerns only.
- **Application services** hold the use-case logic: the login flow and the reserved-name rule.
- **Domain** holds the `User` entity, the `UserRole` enum and `DomainException`.
- **Infrastructure** holds the EF Core `DbContext` and its migrations.

Services throw typed exceptions, and the middleware alone decides how each one maps to an HTTP status.

## Technology stack

| Area | Technology |
|---|---|
| Language / runtime | C# 12, .NET 8 (SDK pinned in `global.json`) |
| API | ASP.NET Core MVC controllers, `Microsoft.AspNetCore.Authentication.JwtBearer`, Swashbuckle |
| Client | Blazor WebAssembly, Bootstrap 5 (template styles) |
| Data | Entity Framework Core 8, SQLite |
| Testing | xUnit, `Microsoft.AspNetCore.Mvc.Testing` |
| CI | GitHub Actions (restore, build, test) |

## Project structure

```
.
├── BlazorWebApi.sln
├── Shared.Contracts/          # DTOs shared by client and API
├── webapi/
│   ├── Application/
│   │   ├── Auth/              # AuthService, JwtOptions, JwtTokenGenerator
│   │   ├── Hello/             # HelloService (reserved-name rule)
│   │   └── Security/          # PasswordHasher (PBKDF2)
│   ├── Controllers/           # AuthController, HelloController
│   ├── Domain/                # User, UserRole, DomainException
│   ├── Infrastructure/        # AppDbContext
│   ├── Middleware/            # ExceptionHandlingMiddleware
│   ├── Migrations/            # EF Core migrations
│   └── Program.cs             # composition root
├── blazorwasm/
│   ├── ApiClients/            # typed client for the Hello endpoints
│   ├── Pages/                 # Login.razor, Hello.razor
│   ├── Services/              # AuthState, AuthMessageHandler
│   └── wwwroot/appsettings.json  # ApiBaseUrl
└── tests/webapi.Tests/        # integration and unit tests
```

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). `global.json` requires 8.0.416 or a later 8.0.x SDK.

No database server is needed. SQLite creates `app.db` on first run.

### Run the API

```bash
dotnet run --project webapi --launch-profile http
```

The API listens on `http://localhost:5234`, and Swagger UI is at `http://localhost:5234/swagger`.

### Run the client

In a second terminal:

```bash
dotnet run --project blazorwasm --launch-profile http
```

Open `http://localhost:5101` and log in with the seeded demo account: username `user`, password `password`.

## Configuration

| Key | Where | Purpose |
|---|---|---|
| `ConnectionStrings:Default` | `webapi/appsettings.json` | SQLite connection string (default `Data Source=app.db`) |
| `Jwt:Issuer`, `Jwt:Audience` | `webapi/appsettings.json` | Token issuer and audience, validated on every request |
| `Jwt:SigningKey` | `webapi/appsettings.Development.json` | HMAC key, at least 32 bytes. The checked-in value is for local development only. |
| `Jwt:ExpiryMinutes` | `webapi/appsettings.json` | Token lifetime (default 60) |
| `Cors:AllowedOrigins` | `webapi/appsettings.Development.json` | Origins allowed to call the API |
| `ApiBaseUrl` | `blazorwasm/wwwroot/appsettings.json` | Base URL the client uses for API calls |

Outside the Development environment, `Jwt:SigningKey` is empty and the API **refuses to start** until you provide one, for example:

```bash
export Jwt__SigningKey="$(openssl rand -base64 48)"
```

## API

All bodies are JSON. Error responses use this shape:

```json
{ "type": "authentication_error", "title": "Authentication failed", "detail": "Invalid username or password." }
```

| Method | Path | Auth | Request body | Success | Errors |
|---|---|---|---|---|---|
| `GET` | `/api/hello/world` | None | none | `200 { "message": "Hello, World!" }` | n/a |
| `POST` | `/api/auth/login` | None | `{ "username": "user", "password": "password" }` | `200 { "accessToken": "<jwt>" }` | `400` missing fields, `401` bad credentials |
| `POST` | `/api/hello/greet` | Bearer | `{ "name": "Sam" }` (2 to 50 characters) | `200 { "message": "Hello, Sam!" }` | `400` validation, `401` missing or invalid token, `409` reserved name (`admin`, `system`) |

## Testing

```bash
dotnet test BlazorWebApi.sln
```

The suite has 19 tests:

- **Integration tests** run the real middleware pipeline, migrations and seeding against a temporary SQLite file. They cover:
  - public and protected access
  - login success and failure (wrong password and unknown user both return `401`)
  - JWT contents (issuer, audience, name, role, expiry)
  - validation errors
  - the reserved-name rule
  - rejection of a tampered token
  - the API refusing to start outside Development without a signing key
- **Unit tests** cover `PasswordHasher`: round trip, wrong password, salt uniqueness, and malformed stored hashes.

The Blazor client has no automated tests.

## Design decisions

- **Shared contracts project.** Client and server compile against the same DTOs, so a field rename is a compile error rather than a runtime mismatch. Validation attributes live on the DTOs for the same reason.
- **One `JwtOptions` instance for issuing and validating.** Earlier versions duplicated the signing key in two places. Binding it once removes that drift risk and makes a missing key a startup failure, not a runtime surprise.
- **Typed exceptions, one mapping point.** Services don't know about HTTP status codes. `InvalidCredentialsException` is separate from `DomainException`, because a failed login is an authentication problem (`401`), not a business rule conflict (`409`).
- **The same error for unknown user and wrong password,** so the endpoint doesn't reveal which usernames exist.
- **Token held in memory on the client.** Nothing persists in `localStorage`, so a page reload logs the user out. That is a deliberate trade-off for a demo.

## Limitations

- Roles are stored on `User` and issued in the token, but no endpoint yet requires the `Admin` role, and there's no way to create users other than the seeded demo account.
- No refresh tokens, logout endpoint, account lockout or rate limiting on login.
- The client doesn't detect token expiry. It surfaces the resulting `401` as an error message.
- SQLite and the demo seed account make this unsuitable for deployment as is.
- The Blazor UI is the default template layout with minimal styling.

## Possible next steps

- Add an `[Authorize(Roles = "Admin")]` endpoint and a registration flow to exercise role-based authorisation end to end.
- Add bUnit tests for the Blazor pages and the typed client's error handling.
- Replace the hand-rolled hasher with ASP.NET Core Identity's `PasswordHasher<T>` if the project grows beyond a learning exercise.

## Licence

MIT. See [LICENSE](LICENSE).

## Author

[mh-husssain](https://github.com/mh-husssain)
