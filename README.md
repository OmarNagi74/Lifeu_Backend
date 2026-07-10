# Life U Backend API

<div align="center">

<img src="https://img.shields.io/badge/.NET-8-512BD4?style=for-the-badge&logo=.net" />
<img src="https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge" />
<img src="https://img.shields.io/badge/PostgreSQL-5112-316192?style=for-the-badge" />
<img src="https://img.shields.io/badge/JWT-Auth-000000?style=for-the-badge&logo=jwt" />
<img src="https://img.shields.io/badge/Railway-Deploy-9B00FF?style=for-the-badge" />
<img src="https://img.shields.io/badge/Docker-Container-2496ED?style=for-the-badge&logo=docker" />

</div>

---

## Overview

RESTful Web API for the **Life U** Android student companion app. Built with **ASP.NET Core (.NET 8)** following clean architecture:

- **API** — Controllers, middleware, Swagger, startup
- **Application** — Business services + DTOs
- **Domain** — Entities + domain interfaces
- **Infrastructure** — EF Core + repositories + security

---

## Live Deployment

| Service | URL |
|---------|-----|
| **API** | `https://backend-production-85b13.up.railway.app/` |
| **Swagger UI** | `https://backend-production-85b13.up.railway.app/` |

---

## Features

- **JWT Authentication** — Register, login, Google Sign-In, password reset
- **CRUD Endpoints** — Tasks, classes, notes, grades, resources, transactions, subjects
- **Google Sign-In** — ID token verification via Google's OAuth2 API
- **Password Reset** — Email-based OTP verification
- **PostgreSQL** — Persistent storage with EF Core
- **Docker** — Containerized deployment on Railway
- **InMemory Fallback** — Graceful degradation when PostgreSQL is unavailable

---

## Authentication

### Register
```bash
curl -X POST https://backend-production-85b13.up.railway.app/api/Auth/register \
  -H 'Content-Type: application/json' \
  -d '{"username":"John","email":"john@example.com","password":"Student123!"}'
```

### Login
```bash
curl -X POST https://backend-production-85b13.up.railway.app/api/Auth/login \
  -H 'Content-Type: application/json' \
  -d '{"usernameOrEmail":"john@example.com","password":"Student123!"}'
```

### Google Sign-In
```bash
curl -X POST https://backend-production-85b13.up.railway.app/api/Auth/google-login \
  -H 'Content-Type: application/json' \
  -d '{"idToken":"<google_id_token>","email":"john@gmail.com","name":"John"}'
```

### Use Token
```bash
TOKEN=<paste-token>
curl -X GET https://backend-production-85b13.up.railway.app/api/Auth/profile \
  -H "Authorization: Bearer $TOKEN"
```

---

## API Endpoints

### Auth
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/Auth/register` | Create account |
| POST | `/api/Auth/login` | Email/password login |
| POST | `/api/Auth/google-login` | Google Sign-In |
| POST | `/api/Auth/reset-password` | Reset password |
| GET | `/api/Auth/profile` | Get user profile |
| PUT | `/api/Auth/profile` | Update profile |

### Data (all require `Authorization: Bearer <token>`)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET/POST | `/api/Tasks` | List / create tasks |
| PUT/DELETE | `/api/Tasks/{id}` | Update / delete task |
| GET/POST | `/api/Classes` | List / create classes |
| DELETE | `/api/Classes/{id}` | Delete class |
| GET/POST | `/api/Notes` | List / create notes |
| DELETE | `/api/Notes/{id}` | Delete note |
| GET/POST | `/api/Grades` | List / create grades |
| DELETE | `/api/Grades/{id}` | Delete grade |
| GET/POST | `/api/Resources` | List / create resources |
| DELETE | `/api/Resources/{id}` | Delete resource |
| GET/POST | `/api/Transactions` | List / create transactions |
| DELETE | `/api/Transactions/{id}` | Delete transaction |
| GET/POST | `/api/Subjects` | List / create subjects |
| PUT/DELETE | `/api/Subjects/{id}` | Update / delete subject |

---

## Database (PostgreSQL)

### ERD

```mermaid
erDiagram
    USERS {
      int Id PK
      string Username
      string Email
      string PasswordHash
      string Role
    }

    CLASSES {
      int Id PK
      string Name
      string TimeRange
      string DayOfWeek
      string Type
      int UserId FK
    }

    NOTES {
      int Id PK
      string Title
      string Content
      string CourseName
      date dateCreated
      int UserId FK
    }

    RESOURCES {
      int Id PK
      string Title
      string Url
      string Category
      string Notes
      string CourseName
      date dateAdded
      int UserId FK
    }

    TASKS {
      int Id PK
      string Title
      string Priority
      bool IsCompleted
      string Category
      string DueDate
      int UserId FK
    }

    GRADES {
      int Id PK
      string CourseName
      string GradeLetter
      int CreditHours
      string Term
      int UserId FK
    }

    TRANSACTIONS {
      int Id PK
      string Title
      decimal Amount
      string Category
      string DateText
      timestamp Timestamp
      int UserId FK
    }

    SUBJECTS {
      int Id PK
      string Name
      string Color
      string Icon
      int UserId FK
    }

    USERS ||--o{ CLASSES : owns
    USERS ||--o{ NOTES : owns
    USERS ||--o{ RESOURCES : owns
    USERS ||--o{ TASKS : owns
    USERS ||--o{ GRADES : owns
    USERS ||--o{ TRANSACTIONS : owns
    USERS ||--o{ SUBJECTS : owns
```

### Database Configuration

The backend reads the connection string from environment variables (in order of priority):

1. `DATABASE_URL` — Railway-style PostgreSQL URI (`postgres://user:pass@host:port/db`)
2. `ConnectionStrings__DefaultConnection` — ADO.NET format

**URI-to-ADO.NET Conversion:**
The app automatically converts `postgres://` URIs to ADO.NET format:
```
Host=host;Port=port;Database=db;Username=user;Password=pass;SSL Mode=Require;Trust Server Certificate=true
```

If no database is configured, the app falls back to **InMemory** provider for development.

---

## Deployment

### Railway (Production)

The app is deployed on Railway with Docker.

**`Dockerfile`:**
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/StudyApp.API/StudyApp.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "StudyApp.API.dll"]
```

**`railway.json`:**
```json
{
  "build": { "builder": "DOCKERFILE", "dockerfilePath": "Dockerfile" },
  "deploy": { "startCommand": "", "healthcheckPath": "/" }
}
```

**Environment Variables (Railway):**
| Variable | Description |
|----------|-------------|
| `DATABASE_URL` | PostgreSQL connection URI |
| `PORT` | Server port (auto-set by Railway) |

### Local Development

```bash
# Prerequisites
# - .NET SDK 8.x
# - PostgreSQL running locally

dotnet run --project src/StudyApp.API/StudyApp.API.csproj --urls http://0.0.0.0:5001
```

Swagger UI: `http://localhost:5001/`

---

## Architecture

```mermaid
flowchart LR
  A[Android App] -->|HTTP + JWT| B[StudyApp.API]
  B --> C[StudyApp.Application]
  C --> D[StudyApp.Domain]
  C --> E[StudyApp.Infrastructure]
  E -->|SQL| F[(PostgreSQL)]
  E -->|EF Core| F
```

---

## Project Structure

```text
src/
  StudyApp.API/              # Controllers, middleware, Swagger, Program.cs
  StudyApp.Application/      # Business services + DTOs
  StudyApp.Domain/           # Entities + domain interfaces
  StudyApp.Infrastructure/   # EF Core, repositories, token/password services
Dockerfile                   # Multi-stage Docker build
railway.json                 # Railway deployment config
.dockerignore                # Docker build exclusions
```

---

## Test Accounts

| Email | Password |
|-------|----------|
| `omarnagi424@gmail.com` | `Student123!` |
| `omarnagi420@gmail.com` | `Student123!` |

---

## Team

| Name | Role |
|------|------|
| Adham Sayed | Software Engineer |
| Omar Nagi | Software Engineer |
| Youssef Atef | Software Engineer |
| Omar Ahmed | Software Engineer |
| Adham Elhadad | Software Engineer |

---

<div align="center">

### Built with ❤️ using .NET 8

</div>
