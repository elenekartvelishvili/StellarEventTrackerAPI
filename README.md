# 🌌 Stellar Event Tracker API

A RESTful Web API built with ASP.NET Core that allows users to register, authenticate, and manage celestial events. Each event is linked to a specific user using JWT-based authentication and Entity Framework Core relationships.

---

##  Features

- User Registration & Login
- JWT Authentication & Authorization
- Password Hashing using ASP.NET Core Identity hasher
- Create, Read, Update, Delete (CRUD) for Celestial Events
- User-specific event ownership (each event belongs to a user)
- Secure endpoints using `[Authorize]`
- Entity Framework Core with SQL Server
- One-to-Many relationship (User → CelestialEvents)

---

##  Tech Stack

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- C#
- Swagger / OpenAPI
- FluentAPI

---

##  Architecture

The project follows a layered architecture:

- **Controllers**: Handle HTTP requests
- **Services**: Business logic layer
- **DbContext**: Database communication using EF Core
- **DTOs**: Data transfer between layers

---

##  Authentication Flow (JWT)

1. User registers with username & password
2. Password is hashed using `PasswordHasher`
3. User logs in and receives a JWT token
4. Token contains UserId as a claim
5. Token is used to authorize requests
6. API extracts UserId from token to link data

---

## 🧾 Database Schema

### Users Table

Id (int, PK)
Username (string)
PasswordHash (string)

### CelestialEvents Table

Id (int, PK)
Title (string)
Type (string)
EventDate (DateTime)
UserId (FK → Users.Id)

---

## 🔗 Relationships

- One User can have many CelestialEvents
- Each CelestialEvent belongs to one User

Implemented using Fluent API:

```csharp
modelBuilder.Entity<User>()
    .HasMany(u => u.CelestialEvents)
    .WithOne(e => e.User)
    .HasForeignKey(e => e.UserId);
```
 API Endpoints
Auth
POST /api/auth/register → Register new user
POST /api/auth/login → Login and receive JWT token
Events
GET /api/events → Get all events
GET /api/events/{id} → Get event by ID
POST /api/events → Create event (Authenticated)
PUT /api/events/{id} → Update event
DELETE /api/events/{id} → Delete event
GET /api/events/my-events → Get events for logged-in user

## Authorization
Protected endpoints require:
 Bearer <JWT_TOKEN>

 ### How to Run
Clone repository
git clone <repo-url>
Update connection string in appsettings.json
Run migrations
dotnet ef database update
Run project
dotnet run
Open Swagger:
https://localhost:<port>/swagger
