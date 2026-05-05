# School Admin Platform

A full-stack school administration and staff performance evaluation platform built for K–12 schools. Administrators and principals can conduct classroom observations, manage performance reviews, track staff goals, and generate AI-powered summaries using Claude.

## Tech Stack

**Backend**
- ASP.NET Core 9 — REST API with JWT authentication
- Entity Framework Core 9 — ORM with code-first migrations
- PostgreSQL 18 — primary database
- ASP.NET Core Identity — user management and role-based access
- Anthropic Claude API — AI-generated summaries and recommendations

**Frontend**
- React 19 with Vite
- Tailwind CSS — styling
- React Query — server state management
- React Router — client-side routing
- Recharts — dashboard charts
- Lucide React — icons

## Features

- **Classroom observation workflow** — multi-step observation form with rubric ratings (1–4) across instruction, engagement, classroom management, and professional practice
- **AI-generated summaries** — Claude analyzes observation data and writes professional 2–3 paragraph summaries suitable for personnel files
- **Performance review workflow** — full review lifecycle from draft → in progress → pending teacher acknowledgment → completed
- **Goal tracking** — SMART goal creation with progress tracking, category tagging, and status management
- **Notes and documentation** — attach notes to observations, goals, and reviews with private/public visibility controls
- **Dashboard and reporting** — live stats, observation score trend chart, and goal status breakdown chart
- **Role-based access** — Admin, Principal, and Teacher roles with appropriate permissions throughout

## Demo Accounts

All accounts use the password `Admin1234!`

| Role | Email |
|------|-------|
| Admin | admin@school.com |
| Principal | principal@school.com |
| Teacher | teacher@school.com |
| Teacher | jsmith@school.com |
| Teacher | mlopez@school.com |
| Teacher | dpatel@school.com |

## Getting Started

### Prerequisites

- .NET 9 SDK — https://dotnet.microsoft.com/download/dotnet/9.0
- Node.js 18+ — https://nodejs.org
- PostgreSQL 18 — https://www.postgresql.org/download

### 1. Clone the repo

```bash
git clone https://github.com/YOURUSERNAME/school-admin-platform.git
cd school-admin-platform
```

### 2. Configure environment variables

Copy the example env file and fill in your values:

```bash
cp SchoolAdmin.Api/.env.example SchoolAdmin.Api/.env
```

`SchoolAdmin.Api/.env`:

```
DB_CONNECTION=Host=localhost;Port=5432;Database=schooladmin;Username=postgres;Password=YOUR_POSTGRES_PASSWORD
JWT_SECRET=your-super-secret-jwt-key-minimum-32-characters-long
ANTHROPIC_API_KEY=sk-ant-your-key-here
```

You can get an Anthropic API key at https://console.anthropic.com. The app works without it but AI summary generation will be unavailable.

### 3. Create the database

```bash
psql -U postgres -c "CREATE DATABASE schooladmin;"
```

### 4. Run migrations

```bash
dotnet ef database update --project SchoolAdmin.Infrastructure/SchoolAdmin.Infrastructure.csproj --startup-project SchoolAdmin.Api/SchoolAdmin.Api.csproj
```

### 5. Start the API

```bash
dotnet run --project SchoolAdmin.Api/SchoolAdmin.Api.csproj
```

The API runs at `http://localhost:5024`.
Swagger UI is available at `http://localhost:5024/swagger`.

The database seeds automatically on first run with demo users, observations, goals, and a performance review.

### 6. Start the frontend

Open a second terminal:

```bash
cd client
npm install
npm run dev
```

The app runs at `http://localhost:5173`.

## Project Structure

```
SchoolAdmin/
├── SchoolAdmin.Api/             # Controllers, Program.cs, DataSeeder
│   └── Controllers/
│       ├── AuthController.cs
│       ├── ObservationsController.cs
│       ├── GoalsController.cs
│       ├── NotesController.cs
│       ├── ReviewsController.cs
│       └── UsersController.cs
├── SchoolAdmin.Core/            # Entities, enums — no external dependencies
│   ├── Entities/
│   │   ├── AppUser.cs
│   │   ├── Observation.cs
│   │   ├── PerformanceReview.cs
│   │   ├── Goal.cs
│   │   └── Note.cs
│   └── Enums/
│       └── Enums.cs
├── SchoolAdmin.Infrastructure/  # EF Core, migrations, AI service
│   ├── Data/
│   │   └── AppDbContext.cs
│   └── Services/
│       └── AiService.cs
└── client/                      # React frontend
    └── src/
        ├── pages/
        │   ├── Dashboard.jsx
        │   ├── Observations.jsx
        │   ├── Goals.jsx
        │   ├── Reviews.jsx
        │   └── Login.jsx
        ├── components/
        │   └── Layout.jsx
        ├── services/
        │   └── api.js
        └── context/
            └── AuthContext.jsx
```

## API Reference

### Auth
| Method | Endpoint | Access | Description |
|--------|----------|--------|-------------|
| POST | /api/auth/register | Public | Register a new user |
| POST | /api/auth/login | Public | Login and receive JWT |

### Observations
| Method | Endpoint | Access | Description |
|--------|----------|--------|-------------|
| GET | /api/observations | All | List observations (teachers see own only) |
| GET | /api/observations/{id} | All | Get observation detail |
| POST | /api/observations | Admin, Principal | Create observation |
| PUT | /api/observations/{id} | Admin, Principal | Update observation |
| PATCH | /api/observations/{id}/status | Admin, Principal | Update status |
| POST | /api/observations/{id}/ai-summary | Admin, Principal | Generate AI summary |

### Goals
| Method | Endpoint | Access | Description |
|--------|----------|--------|-------------|
| GET | /api/goals | All | List goals |
| GET | /api/goals/{id} | All | Get goal detail |
| POST | /api/goals | All | Create goal |
| PUT | /api/goals/{id} | All | Update goal |
| PATCH | /api/goals/{id}/progress | All | Update progress |
| DELETE | /api/goals/{id} | All | Delete goal |

### Reviews
| Method | Endpoint | Access | Description |
|--------|----------|--------|-------------|
| GET | /api/reviews | All | List reviews |
| GET | /api/reviews/{id} | All | Get review detail |
| POST | /api/reviews | Admin, Principal | Create review |
| PATCH | /api/reviews/{id}/status | Admin, Principal | Update status |
| PATCH | /api/reviews/{id}/response | Teacher | Submit teacher response |

### Users
| Method | Endpoint | Access | Description |
|--------|----------|--------|-------------|
| GET | /api/users | Admin, Principal | List all users |
| GET | /api/users/teachers | All | List teachers for dropdowns |

## Database Schema

- **AspNetUsers** — users with FullName, Department, HireDate, IsActive
- **Observations** — classroom observations with rubric ratings and AI summary field
- **PerformanceReviews** — review cycles with overall rating, summary, AI recommendations, teacher response
- **Goals** — professional goals with category, status, and progress tracking
- **Notes** — documentation attached to observations, goals, or reviews with private/public flag

## Architecture Decisions

**Three-project structure** separates concerns cleanly — Core has zero external dependencies and contains only entities and enums. Infrastructure handles all data access and external service calls. Api contains only controllers and middleware. This means business logic is never tangled with database or HTTP concerns.

**JWT with ASP.NET Core Identity** gives full control over token claims and role assignment without relying on external auth providers. Roles are stored in the database and checked via policy-based authorization.

**React Query** manages all server state — caching, background refetching, and cache invalidation on mutations. This keeps components clean and avoids prop drilling state through the component tree.

**AI as an enhancement, not a dependency** — all core workflows function without an API key. AI features are opt-in buttons rather than blocking steps in the workflow.