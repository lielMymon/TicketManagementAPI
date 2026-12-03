# Ticket Management API

A RESTful API built with **ASP.NET Core, Entity Framework Core, and PostgreSQL** for managing support tickets through event-driven processing.

## Features

- Create new tickets and update existing ticket statuses.
- Event validation and error handling.
- Idempotency using unique Event IDs to prevent duplicate event processing.
- Persistent data storage using PostgreSQL.
- Automated tests using xUnit.

## Tech Stack

- C# / ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL / Npgsql
- xUnit

## Architecture

The project follows a layered architecture:

- **Controllers** – Handle HTTP requests.
- **Services** – Implement business logic and event processing.
- **Repositories** – Handle database operations.
- **Models** – Represent tickets and processed events.

## Database Design

Two main entities:

- **Ticket** – Stores the current state of each ticket.
- **ProcessedEvent** – Tracks processed Event IDs to prevent duplicate processing.

## Getting Started

### Prerequisites
- .NET SDK
- PostgreSQL

### Run the application

1. Clone the repository.
2. Create a PostgreSQL database named `TicketsDb`.
3. Configure your local connection string.
4. Apply migrations:

```bash
dotnet ef database update --project Api
```

5. Run the API:

```bash
dotnet run --project Api
```

### Run tests

```bash
dotnet test Api.Tests/Api.Tests.csproj
```

---

**Author:** Liel Salem