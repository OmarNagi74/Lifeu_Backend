# 📚 Study Companion Web API

<div align="center">

<img src="https://img.shields.io/badge/.NET-8-512BD4?style=for-the-badge&logo=.net" />
<img src="https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge" />
<img src="https://img.shields.io/badge/PostgreSQL-5112-316192?style=for-the-badge" />
<img src="https://img.shields.io/badge/JWT-Auth-000000?style=for-the-badge&logo=jwt" />

</div>

---

## ✨ Overview
Study Companion is a RESTful Web API built with **ASP.NET Core (.NET 8)** following a clean architecture style:

- **API (Controllers + Program)**
- **Application (Services + DTOs)**
- **Domain (Entities + Interfaces)**
- **Infrastructure (EF Core + Repositories + Security)**

The API supports:
- Authentication (JWT)
- CRUD endpoints for notes, classes, tasks, resources, grades, transactions
- Swagger UI for easy testing

---

## 🧭 Base URL
When running locally (default in this project):

- **API:** `http://localhost:5001`
- **Swagger UI:** `http://localhost:5001/`

---

## 🔐 Authentication (JWT)
### Login
- `POST /api/Auth/login`

### Use token
Header:
- `Authorization: Bearer <token>`

> Swagger UI is configured with a **Bearer** security scheme.

---

## 🗄️ Database (PostgreSQL)
This project uses PostgreSQL via EF Core.

### Connection string (edit if needed)
`src/StudyApp.API/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5112;Database=life_u;Username=omarnagi;Password=..."
  }
}
```

### DB Diagram (ERD - conceptual)
> Based on the entity sets used by EF Core migrations/seed.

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
      string Description
      date DueDate
      bool IsCompleted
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

    USERS ||--o{ CLASSES : owns
    USERS ||--o{ NOTES : owns
    USERS ||--o{ RESOURCES : owns
    USERS ||--o{ TASKS : owns
    USERS ||--o{ GRADES : owns
    USERS ||--o{ TRANSACTIONS : owns
```

### How migrations/seed work
On startup, EF Core will:
- apply migrations (if needed)
- seed baseline users/content

---

## ▶️ Run the Project
### Prerequisites
- .NET SDK (8.x)
- PostgreSQL running

### Commands
From the repository root:

```bash
dotnet run --project src/StudyApp.API/StudyApp.API.csproj --urls http://0.0.0.0:5001
```

Swagger:

```text
http://localhost:5001/
```

---

## 🧪 Architecture Diagram
```mermaid
flowchart LR
  A[Client (Android/Web/Postman)] -->|HTTP + JWT| B[StudyApp.API
Controllers]
  B --> C[StudyApp.Application
Services + DTOs]
  C --> D[StudyApp.Domain
Entities + Interfaces]
  C --> E[StudyApp.Infrastructure
EF Core + Repositories + Security]
  E -->|SQL| F[(PostgreSQL)]
```

---

## 🧪 Quick API Test (example)
### 1) Login

```bash
curl -sS -X POST http://localhost:5001/api/Auth/login \
  -H 'Content-Type: application/json' \
  -d '{"usernameOrEmail":"student","password":"Student123!"}'
```

### 2) Call an authenticated endpoint (example)

```bash
TOKEN=<paste-token>
curl -sS -X POST http://localhost:5001/api/Classes \
  -H 'Content-Type: application/json' \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"name":"Test Class","timeRange":"13:00-14:00","dayOfWeek":"Thu","type":"Lecture"}'
```

---

## 🧩 Project Structure
```text
src/
  StudyApp.API/           # Controllers, middleware, swagger, startup
  StudyApp.Application/  # Business services + DTOs
  StudyApp.Domain/       # Entities + domain interfaces
  StudyApp.Infrastructure/ # EF Core, repositories, token/password services
```

---

## 📌 Useful Notes
- CORS is enabled broadly via a permissive policy (`AllowAll`) to simplify mobile/local development.
- Swagger is served at the app root (`RoutePrefix = string.Empty`).

---

## 🛠️ Contributing
Pull requests are welcome.

---

<div align="center">

### Built with ❤️ using .NET 8

<img src="https://img.shields.io/badge/stay--curious-ff4d6d?style=for-the-badge" />

</div>

