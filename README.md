# SOAP to REST API — Blog Application

A full-stack solution that wraps a legacy **WCF / SOAP** blog service with a modern **ASP.NET Core REST API**, allowing any HTTP client to interact with the blog data using standard JSON over REST — without ever touching SOAP directly.

---

## Table of Contents

- [Overview](#overview)
- [Solution Structure](#solution-structure)
- [Architecture](#architecture)
- [Projects](#projects)
  - [WcfServiceBlogApp — Legacy SOAP Service](#wcfserviceblogapp--legacy-soap-service)
  - [CoreWebApi — REST Facade](#corewebapi--rest-facade)
- [REST API Endpoints](#rest-api-endpoints)
- [Authentication & Authorization](#authentication--authorization)
- [Configuration](#configuration)
- [Resilience — Retry & Circuit Breaker](#resilience--retry--circuit-breaker)
- [Error Handling](#error-handling)
- [Getting Started](#getting-started)
- [Running Tests](#running-tests)
- [Tech Stack](#tech-stack)

---

## Overview

The project demonstrates how to **modernize a legacy WCF/SOAP service** by placing a clean REST API in front of it. The REST API (`CoreWebApi`) acts as a transparent facade: it accepts standard HTTP/JSON requests from clients, translates them into WCF SOAP calls using the `System.ServiceModel` client stack, maps the SOAP responses back to JSON DTOs, and returns the result.

```
REST Client  ──►  CoreWebApi (ASP.NET Core 10)  ──►  WcfServiceBlogApp (WCF / .NET Framework 4.8)
   JSON               HTTP + JWT Auth                    SOAP / BasicHttpBinding
```

---

## Solution Structure

```
SoapToRestApiWithDotNet/
├── CoreWebApi/                         # REST API (ASP.NET Core 10)
│   ├── Controllers/                    # HTTP endpoints
│   ├── Middleware/                     # Global exception handling
│   ├── src/
│   │   ├── Domain/                     # Entities, interfaces, exceptions
│   │   ├── Application/                # DTOs, services, validators, mappings
│   │   └── Infrastructure/            # SOAP client, repositories, resilience
│   └── tests/
│       ├── Unit/                       # Unit tests (services, mappings, middleware)
│       └── Integration/               # Integration tests per resource
└── WcfServiceBlogApp/                  # Legacy WCF service (.NET Framework 4.8)
    ├── Contracts/                      # ServiceContract + DataContract definitions
    ├── Services/                       # BlogService implementation
    ├── Domain/                         # Entities + repositories
    └── Infrastructure/                # In-memory and SQL repository factories
```

---

## Architecture

The `CoreWebApi` project follows **Clean Architecture** with four layers:

| Layer | Project | Responsibility |
|---|---|---|
| **Presentation** | `CoreWebApi` (host) | Controllers, middleware, DI composition root |
| **Application** | `CoreWebApi.Application` | DTOs, service interfaces, service implementations, FluentValidation validators, AutoMapper profiles |
| **Domain** | `CoreWebApi.Domain` | Entity models, repository interfaces, domain exceptions |
| **Infrastructure** | `CoreWebApi.Infrastructure` | WCF channel factory, SOAP repositories, AutoMapper SOAP→Domain profiles, Polly resilience policies |

Dependency direction: `Presentation → Application → Domain ← Infrastructure`

### SOAP Integration Flow

```
Controller
   │
   ▼
Application Service  (IArticleService, IAuthorService, …)
   │
   ▼
Domain Repository Interface  (IArticleRepository, …)
   │
   ▼
Infrastructure Repository   (calls IBlogServiceContract via WCF ChannelFactory)
   │
   ▼
WCF SOAP Proxy  ──SOAP/HTTP──►  WcfServiceBlogApp
```

SOAP response types are mapped to Domain entities by `SoapMappingProfile`, and Domain entities are mapped to DTOs by `ApplicationMappingProfile` — both registered with **AutoMapper**.

---

## Projects

### WcfServiceBlogApp — Legacy SOAP Service

- **Framework:** .NET Framework 4.8  
- **Binding:** `BasicHttpBinding` (HTTP + SOAP 1.1)  
- **Database:** SQL Server LocalDB (`BlogAppDb`) with an in-memory fallback  
- **Exposes operations for:** Articles, Authors, Categories, Comments  
- **WSDL:** available at `http://localhost:49676/BlogService.svc?wsdl` when running

Data contracts:

| Contract | Description |
|---|---|
| `ArticleData` | Blog article with title, body, author, category |
| `AuthorData` | Author name and details |
| `CategoryData` | Article category |
| `CommentData` | Comment on an article with approval status |

### CoreWebApi — REST Facade

- **Framework:** ASP.NET Core 10 / .NET 10  
- **Pattern:** Clean Architecture, repository pattern  
- **Authentication:** JWT Bearer (symmetric key in dev, OIDC authority in prod)  
- **API Docs:** NSwag / Swagger UI (development only)  
- **Validation:** FluentValidation with automatic model-state integration  

---

## REST API Endpoints

Base URL: `https://localhost:{port}/api`

### Articles

| Method | Route | Scope | Description |
|---|---|---|---|
| `GET` | `/api/articles` | `blog.read` | Get all articles |
| `GET` | `/api/articles/{id}` | `blog.read` | Get article by ID |
| `GET` | `/api/articles/by-category/{categoryId}` | `blog.read` | Get articles by category |
| `GET` | `/api/articles/by-author/{authorId}` | `blog.read` | Get articles by author |
| `POST` | `/api/articles` | `blog.write` | Create a new article |
| `PUT` | `/api/articles/{id}` | `blog.write` | Update an existing article |
| `DELETE` | `/api/articles/{id}` | `blog.delete` | Delete an article |

### Authors

| Method | Route | Scope | Description |
|---|---|---|---|
| `GET` | `/api/authors` | `blog.read` | Get all authors |
| `GET` | `/api/authors/{id}` | `blog.read` | Get author by ID |
| `POST` | `/api/authors` | `blog.write` | Create a new author |
| `DELETE` | `/api/authors/{id}` | `blog.delete` | Delete an author |

### Categories

| Method | Route | Scope | Description |
|---|---|---|---|
| `GET` | `/api/categories` | `blog.read` | Get all categories |
| `GET` | `/api/categories/{id}` | `blog.read` | Get category by ID |
| `POST` | `/api/categories` | `blog.write` | Create a new category |

### Comments (nested under Article)

| Method | Route | Scope | Description |
|---|---|---|---|
| `GET` | `/api/articles/{articleId}/comments` | `blog.read` | Get all comments for an article |
| `POST` | `/api/articles/{articleId}/comments` | `blog.write` | Add a comment to an article |
| `PATCH` | `/api/articles/{articleId}/comments/{id}/approve` | `blog.moderate` | Approve a comment |
| `DELETE` | `/api/articles/{articleId}/comments/{id}` | `blog.delete` | Delete a comment |

---

## Authentication & Authorization

The API uses **JWT Bearer authentication** with scope-based authorization policies.

| Policy | Required Scope | Used By |
|---|---|---|
| `ReadPolicy` | `blog.read` | All GET endpoints |
| `WritePolicy` | `blog.write` | POST and PUT endpoints |
| `DeletePolicy` | `blog.delete` | DELETE endpoints |
| `ModeratePolicy` | `blog.moderate` | Comment approval |

### Development Token Generator

A helper endpoint is available **in Development mode only** to generate signed JWTs for testing:

```
GET /dev/token?scopes=blog.read,blog.write,blog.delete,blog.moderate
```

Returns:
```json
{
  "token": "<signed JWT>"
}
```

Copy this token and use it as a `Bearer` token in the `Authorization` header.

---

## Configuration

### `appsettings.json`

```json
{
  "Soap": {
    "EndpointUrl": "http://localhost:49676/BlogService.svc",
    "TimeoutSeconds": 30,
    "MaxReceivedMessageSizeMb": 5,
    "RetryCount": 3,
    "CircuitBreakerThreshold": 5,
    "CircuitBreakerBreakDurationSeconds": 30
  },
  "Jwt": {
    "Authority": "https://your-identity-provider",
    "Audience": "blog-api"
  }
}
```

### `appsettings.Development.json`

```json
{
  "Jwt": {
    "SigningKey": "dev-only-secret-key-must-be-at-least-32-chars!",
    "Issuer": "blog-api-dev",
    "Audience": "blog-api"
  }
}
```

> **Note:** When `Jwt:SigningKey` is present (development), the API validates tokens locally using a symmetric key — no external identity provider is required. In production, omit `SigningKey` and set `Jwt:Authority` to your OIDC provider (Auth0, Azure AD, Keycloak, etc.).

---

## Resilience — Retry & Circuit Breaker

All calls to the WCF SOAP service are wrapped with **Polly** resilience policies (configured in `ResiliencePolicies.cs`):

| Policy | Behaviour |
|---|---|
| **Retry** | Retries up to `RetryCount` times on `CommunicationException`, `TimeoutException`, or `EndpointNotFoundException`, using exponential back-off (2ˢ seconds per attempt) |
| **Circuit Breaker** | Opens the circuit after `CircuitBreakerThreshold` consecutive failures, blocking calls for `CircuitBreakerBreakDurationSeconds` seconds |
| **Combined** | Both policies are wrapped together — retry runs inside the circuit breaker |

The policies are registered as singletons in DI and injected into all infrastructure repositories.

---

## Error Handling

The `ExceptionHandlingMiddleware` catches all unhandled exceptions and returns a consistent **RFC 7807 Problem Details** JSON response:

| Exception | HTTP Status | Title |
|---|---|---|
| `NotFoundException` | `404 Not Found` | Resource Not Found |
| `ValidationException` | `422 Unprocessable Entity` | Validation Failed |
| `SoapFaultException` | `502 Bad Gateway` | Upstream Service Error |
| `FaultException` | `502 Bad Gateway` | SOAP Fault |
| `CommunicationException` | `503 Service Unavailable` | Service Unavailable |
| `TimeoutException` | `408 Request Timeout` | Request Timeout |
| `DomainException` | `400 Bad Request` | Domain Error |
| Any other | `500 Internal Server Error` | Internal Server Error |

Example error response:
```json
{
  "type": "https://httpstatuses.com/404",
  "title": "Resource Not Found",
  "status": 404,
  "detail": "Article with id 99 was not found.",
  "traceId": "00-abc123-def456-00"
}
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio 2022+](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) with C# Dev Kit
- SQL Server LocalDB (for the WCF service SQL backend, optional — in-memory mode works out of the box)
- IIS Express or IIS (to host the WCF `.svc` service)

### 1. Start the WCF Service

Open `WcfServiceBlogApp` in Visual Studio and run it with IIS Express. It will start at:

```
http://localhost:49676/BlogService.svc
```

Verify it is running by visiting the WSDL:
```
http://localhost:49676/BlogService.svc?wsdl
```

### 2. Configure the REST API

The SOAP endpoint URL is already set in `appsettings.json`. If your WCF service runs on a different port, update:

```json
"Soap": {
  "EndpointUrl": "http://localhost:{YOUR_PORT}/BlogService.svc"
}
```

### 3. Run the REST API

```bash
cd CoreWebApi
dotnet run
```

By default the API listens on `https://localhost:7xxx` (see `launchSettings.json`).

### 4. Explore the API

Navigate to the Swagger UI (Development mode only):

```
https://localhost:{port}/swagger
```

### 5. Authenticate

Generate a dev token:

```
GET https://localhost:{port}/dev/token?scopes=blog.read,blog.write,blog.delete,blog.moderate
```

Copy the `token` value and click **Authorize** in Swagger UI, entering `<your-token>`.

---

## Running Tests

```bash
# Unit tests
cd CoreWebApi/tests/Unit
dotnet test

# Integration tests (requires the WCF service to be running)
cd CoreWebApi/tests/Integration
dotnet test
```

---

## Tech Stack

| Component | Technology |
|---|---|
| REST API Framework | ASP.NET Core 10 |
| Legacy SOAP Service | WCF (.NET Framework 4.8) |
| SOAP Client | `System.ServiceModel.Http` (CoreWCF client) |
| Object Mapping | AutoMapper 16 |
| Request Validation | FluentValidation 12 |
| Resilience | Polly (retry + circuit breaker) |
| Authentication | JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`) |
| API Documentation | NSwag / Swagger UI |
| Database (WCF) | SQL Server LocalDB / In-Memory |
| Testing | xUnit (unit + integration) |
