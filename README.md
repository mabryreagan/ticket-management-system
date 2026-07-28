# Ticket Management System

A full-stack ticket management application built with Angular, ASP.NET Core, PostgreSQL, and Docker. The system supports role-based ticket workflows for standard users, technicians, and administrators.

This project was developed as a software engineering capstone and is structured as a portfolio-ready full-stack application with authentication, authorization, CRUD operations, search, reports, validation, unit tests, and containerized deployment.

## Project Overview

The Ticket Management System is designed for an organization that needs a simple internal support workflow. Users can submit tickets, technicians can work assigned tickets, and administrators can manage tickets, users, assignments, and reports.

The application uses a separate Angular frontend, ASP.NET Core backend API, and PostgreSQL database. Docker Compose is used to run the full stack together in containers.

## Features

- User registration and login
- JWT authentication
- Role-based authorization for User, Technician, and Admin accounts
- Password hashing using ASP.NET Core password hashing utilities
- Ticket creation, viewing, updating, assignment, and deletion
- Technician ticket assignment by administrators
- Ticket search with multiple result rows
- Filtering by ticket term, status, priority, and assignment state
- Admin user management for role updates and user deletion
- Protection against administrators deleting or demoting their own account
- Ticket summary report with title, generated timestamp, and multiple columns
- Technician workload report showing assigned ticket counts by status
- Backend validation for request data and enum values
- Frontend validation for common form inputs
- xUnit backend tests for authentication and authorization behavior
- Docker-based deployment with frontend, backend, and database containers

## Tech Stack

| Area | Technology |
| --- | --- |
| Frontend | Angular, TypeScript, HTML, CSS, Tailwind CSS |
| Backend | ASP.NET Core, C#, REST API |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Authentication | JWT bearer authentication |
| Password Security | ASP.NET Core PasswordHasher |
| Testing | xUnit |
| Deployment | Docker, Docker Compose, nginx |
| Cloud Deployment | DigitalOcean Ubuntu Droplet |

## User Roles

| Role | Main Capabilities |
| --- | --- |
| User | Register, log in, create tickets, view created tickets, search authorized tickets |
| Technician | Log in, view assigned tickets, update ticket status, search authorized tickets |
| Admin | Manage all tickets, assign tickets, update ticket data, delete tickets, manage users, view reports |

## Project Structure

```text
Task_3_TicketAPI/
+-- Backend/
|   +-- Controllers/
|   +-- Data/
|   +-- DTO/
|   +-- Migrations/
|   +-- Models/
|   +-- Services/
|   +-- tests/
|   +-- Dockerfile
|   +-- Ticket_API.csproj
+-- Frontend/
|   +-- src/app/core/
|   +-- src/app/features/
|   +-- Dockerfile
|   +-- nginx.conf
+-- docker-compose.yml
+-- .env.example
+-- README.md
```

## Architecture

The frontend is an Angular single-page application served by nginx. The backend is an ASP.NET Core Web API that exposes REST endpoints for authentication, tickets, users, and reports. PostgreSQL stores users, tickets, role values, ticket status, ticket priority, and assignment relationships.

When running with Docker Compose, the frontend, backend, and database run as separate containers on the same Docker network. The frontend exposes port `80` to the host machine. The backend and database remain internal to the Docker network, and nginx forwards API requests from `/api` to the backend service.

## Local Setup with Docker

### Prerequisites

- Git
- Docker Desktop or Docker Engine
- Docker Compose

### 1. Clone the Repository

```bash
git clone <repository-url>
cd Task_3_TicketAPI
```

### 2. Create an Environment File

Copy the example environment file and update the values for your local or deployment environment.

```bash
cp .env.example .env
```

On Windows PowerShell:

```powershell
Copy-Item .env.example .env
```

The `.env` file should contain values for the PostgreSQL database and JWT configuration:

```env
POSTGRES_DB=ticketdb
POSTGRES_USER=ticketuser
POSTGRES_PASSWORD=change-me

JWT_KEY=change-this-to-a-long-random-secret
JWT_ISSUER=TicketAPI
JWT_AUDIENCE=TicketAPIUsers
```

Do not commit the `.env` file to source control.

### 3. Start the Containers

```bash
docker compose up -d --build
```

If using an older Docker Compose installation:

```bash
docker-compose up -d --build
```

### 4. Apply Database Migrations

The PostgreSQL container starts with an empty database. Entity Framework migrations must be applied before users, tickets, assignments, or reports can be stored.

If the .NET SDK and Entity Framework tools are installed locally, migrations can be applied from the backend project:

```bash
cd Backend
dotnet ef database update
```

For a server that only has Docker installed, migrations can also be run from a temporary .NET SDK container connected to the same Docker network. This keeps the deployed backend image smaller because the final backend container only needs the ASP.NET runtime, not the full SDK.

### 5. Open the Application

After the containers are running and the database has been migrated, open:

```text
http://localhost
```

## Useful Docker Commands

Check running containers:

```bash
docker compose ps
```

View logs:

```bash
docker compose logs
```

Stop the containers while preserving database data:

```bash
docker compose down
```

Remove containers and database volume data:

```bash
docker compose down -v
```

Only use `docker compose down -v` when the database data should be permanently removed.

## Testing

Backend tests are located in:

```text
Backend/tests/Ticket_API.Tests/
```

Run the backend test project with:

```bash
cd Backend
dotnet test
```

The included tests cover authentication failure behavior, authorization behavior, and controller-level API logic.

## Deployment

This application was deployed to a DigitalOcean Ubuntu Droplet using Docker Compose. The deployment used three containers:

- `ticket_frontend`: nginx serving the Angular build and forwarding `/api` requests
- `ticket_backend`: ASP.NET Core API running on container port `8080`
- `ticket_postgres`: PostgreSQL database with a persistent Docker volume

Only the frontend container exposes a public port. The backend and database communicate over Docker's internal network.

A live demo URL can be added here if the application is actively deployed.

## Demo Accounts

If the optional seed data has been loaded, the following demo accounts can be used:

| Role | Email | Password |
| --- | --- | --- |
| Admin | admin@test.com | Password123! |
| Technician | taylor.tech@test.com | Password123! |
| User | alex.user@test.com | Password123! |

## Security Notes

- Passwords are stored as hashes, not plain text.
- ASP.NET Core password hashing handles password salt generation and storage inside the hashed password value.
- JWT settings are loaded from environment variables.
- The `.env` file should remain private and should not be committed.
- Role-based authorization controls access to protected backend endpoints.
- Admin self-delete and self-role-change protections reduce the risk of removing all administrator access.

## Portfolio Notes

This project demonstrates full-stack software engineering skills across frontend development, backend API development, relational database design, authentication, authorization, testing, Docker containerization, and cloud deployment.

Key implementation areas include:

- Angular standalone components and routing
- ASP.NET Core controllers, services, DTOs, and dependency injection
- Entity Framework Core models, relationships, migrations, and queries
- PostgreSQL persistence
- JWT authentication and role-based authorization
- Dockerfiles for frontend and backend image creation
- Docker Compose orchestration for multi-container deployment
