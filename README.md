# School Admin Platform

A full-stack school administration and staff performance evaluation platform built with ASP.NET Core, React, and PostgreSQL. Features AI-powered observation summaries and recommendations powered by Claude.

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

- **Classroom observation workflow** — multi-step observation form with rubric ratings, strengths, areas for growth, and next steps
- **AI-generated summaries** — Claude analyzes observation data and writes professional personnel file summaries
- **Performance review workflow** — full review lifecycle from draft through teacher acknowledgment
- **Goal tracking** — SMART goal creation with progress tracking and status management
- **Notes and documentation** — attach notes to observations, goals, and reviews with private/public visibility
- **Dashboard and reporting** — live stats, observation score trends, and goal status charts
- **Role-based access** — Admin, Principal, and Teacher roles with appropriate permissions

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

- .NET 9 SDK
- Node.js 18+
- PostgreSQL 18

### 1. Clone the repo

```bash