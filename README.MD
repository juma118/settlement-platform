# 🏢 Digital Transactions & Settlement Platform

> A cloud-ready, enterprise-grade real estate transaction and settlement management system built with **ASP.NET Core**, **Angular**, and a **SQL Server-style relational design** — simulating end-to-end business workflows for property transactions, approvals, and settlements.

<p align="center">
  <img alt=".NET 8" src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white">
  <img alt="Angular" src="https://img.shields.io/badge/Angular-18+-DD0031?logo=angular&logoColor=white">
  <img alt="TypeScript" src="https://img.shields.io/badge/TypeScript-3178C6?logo=typescript&logoColor=white">
  <img alt="Docker" src="https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white">
  <img alt="License" src="https://img.shields.io/badge/license-MIT-green">
</p>

This project demonstrates full-stack engineering capabilities, domain-driven design, REST API architecture, and AI-assisted workflows aligned with modern enterprise transformation systems.

---

## 📑 Table of Contents

- [Overview](#-overview)
- [Architecture](#-architecture)
- [Tech Stack](#️-tech-stack)
- [Key Features](#-key-features)
- [Domain Modeling](#-domain-modeling)
- [Security](#-security)
- [Running the Project](#-running-the-project)
- [API Design](#-api-design)
- [Testing Strategy](#-testing-strategy)
- [Scalability Considerations](#-scalability-considerations)
- [AI Usage in Development](#-ai-usage-in-development)
- [Future Improvements](#-future-improvements)
- [Author Notes](#-author-notes)

---

## 🚀 Overview

The platform models a simplified but realistic real estate transaction lifecycle system, supporting:

- 🏠 Property listing and management
- 🔄 Transaction lifecycle orchestration (`draft → verification → payment → settlement → closed`)
- 👥 Role-based access control (buyer, seller, agent, admin)
- 📄 Document tracking and audit logs
- 🤖 AI-assisted transaction summarization

The system is designed using **clean architecture principles**, ensuring separation of concerns, scalability, and maintainability.

---

## 🧱 Architecture

The system follows a modular **backend + SPA frontend** architecture:

```text
        Frontend (Angular 18+)
                  │
                  ▼
        API Gateway (ASP.NET Core)
                  │
                  ▼
        Modular Backend Services
        ├── Auth Service
        ├── Property Service
        ├── Transaction Service
        ├── Payment Simulation Service
        └── Notification Service
                  │
                  ▼
        Database (SQL Server / PostgreSQL)
```

### Design Principles

- **Clean Architecture** — Domain / Application / Infrastructure / API layers
- **SOLID** principles
- **RESTful** API standards
- Separation of business logic and infrastructure concerns
- Stateless authentication (**JWT**)

---

## 🛠️ Tech Stack

| Layer | Technologies |
| --- | --- |
| **Backend** | ASP.NET Core 8 Web API · C# (.NET 8) · Entity Framework Core · SQL Server (or PostgreSQL-compatible schema) · JWT Authentication · Swagger / OpenAPI |
| **Frontend** | Angular 18+ · TypeScript · RxJS · Angular Material · Reactive Forms · HTTP Interceptors |
| **DevOps / Infrastructure** | Docker & Docker Compose · Nginx (optional reverse proxy) · CI/CD-ready (GitHub Actions compatible) · Kubernetes manifests (basic templates) |
| **AI Integration** | OpenAI / Claude API (configurable provider) · AI-powered transaction summarization · Optional document intelligence module |

---

## 📦 Key Features

### 🏠 Property Management
- Create, update, and manage property listings
- Image and metadata support
- Status tracking (`available`, `pending`, `sold`)

### 🔄 Transaction Lifecycle Engine
- Multi-stage workflow: `Draft → Verification → Payment → Settlement → Completed`
- State transition validation
- Audit logging for each state change

### 👥 Role-Based Access Control
- **Admin** — full system access
- **Agent** — manage listings and transactions
- **Buyer / Seller** — manage personal transactions

### 📄 Document Management
- Attach supporting documents per transaction
- Track verification status
- Audit trail per document

### 🤖 AI Assistant Module
- Generates transaction summaries
- Extracts key insights from transaction data
- Produces human-readable reports for stakeholders

---

## 🧠 Domain Modeling

Core entities:

- `User`
- `Role`
- `Property`
- `Transaction`
- `TransactionStage`
- `Document`
- `AuditLog`

Each entity is designed with relational integrity and auditability in mind, following enterprise data modeling practices.

---

## 🔐 Security

- JWT-based authentication
- Role-based authorization policies
- Input validation and DTO isolation
- Secure API layering
- Environment-based configuration for secrets

---

## 🐳 Running the Project

### Prerequisites

- .NET SDK (9.0 — see note below)
- Node.js 18+ (built and tested on Node 22)
- Docker (optional but recommended)

> **Note:** The codebase targets **.NET 9**. The README originally specified .NET 8; the projects were pinned to net9.0 to match the available SDK. The layering and packages are otherwise unchanged.

### Backend Setup

```bash
cd backend
dotnet restore SettlementPlatform.sln
dotnet run --project src/SettlementPlatform.Api
```

By default the API uses a local **SQLite** database (`settlement.db`) that is created and seeded automatically on first run — no external database required. Set `Database:Provider` to `SqlServer` (and a matching connection string) to target SQL Server.

- Swagger UI: **http://localhost:5080/swagger**
- Health check: **http://localhost:5080/health**

**Seeded demo accounts** (password `Password123!`):

| Email | Role |
| --- | --- |
| `admin@settlement.local` | Admin |
| `agent@settlement.local` | Agent |
| `seller@settlement.local` | Seller |
| `buyer@settlement.local` | Buyer |

### Frontend Setup

```bash
cd frontend
npm install
npm start
```

Frontend available at: **http://localhost:4200** (proxied API base configured in `src/environments/`).

### Run the Tests

```bash
cd backend
dotnet test SettlementPlatform.sln
```

### Docker Setup (Recommended)

```bash
docker-compose up --build
```

Includes:

- **API** service (ASP.NET Core, port `5080`) — uses the SQL Server container
- **Frontend** service (Angular built and served via Nginx, port `8081`, proxies `/api`)
- **Database** container (SQL Server 2022)

### Project Structure

```text
settlement-platform/
├── backend/
│   ├── SettlementPlatform.sln
│   ├── src/
│   │   ├── SettlementPlatform.Domain/          # Entities, enums, state machine (no dependencies)
│   │   ├── SettlementPlatform.Application/      # DTOs, services, interfaces, business rules
│   │   ├── SettlementPlatform.Infrastructure/   # EF Core, JWT, hashing, AI provider, seeding
│   │   └── SettlementPlatform.Api/              # Controllers, middleware, DI, Program.cs
│   └── tests/SettlementPlatform.Tests/          # xUnit unit + service-integration tests
├── frontend/                                    # Angular 18 standalone SPA
├── docs/architecture.md
└── docker-compose.yml
```

---

## 📊 API Design

Example endpoints:

**Authentication**
```http
POST /api/auth/login
POST /api/auth/register
```

**Properties**
```http
GET    /api/properties
POST   /api/properties
PUT    /api/properties/{id}
DELETE /api/properties/{id}
```

**Transactions**
```http
POST   /api/transactions
GET    /api/transactions/{id}
PATCH  /api/transactions/{id}/stage
```

**AI**
```http
POST /api/ai/transaction-summary/{transactionId}
```

---

## 🧪 Testing Strategy

- **Unit tests (xUnit)** — transaction lifecycle state machine, PBKDF2 password hasher
- **Service-layer integration tests** — `TransactionService` exercised against an in-memory SQLite database (create, lifecycle advancement, illegal-transition guards, property status side-effects)
- Run with `dotnet test` — 24 tests, green

---

## 📈 Scalability Considerations

- Stateless API design for horizontal scaling
- Modular service decomposition (microservice-ready)
- Database normalization with indexing strategy
- Optional event-driven extension (Kafka / RabbitMQ-ready design)
- Containerized deployment for cloud environments

---

## 🤖 AI Usage in Development

This project incorporates AI-assisted development practices:

- Code generation assistance (Claude / OpenAI)
- API scaffolding acceleration
- Business logic summarization
- Documentation generation support

This reflects real-world adoption of agentic coding workflows in modern enterprise teams.

---

## 📌 Future Improvements

- [ ] Kubernetes production deployment
- [ ] Event-driven architecture with message broker
- [ ] Real payment gateway integration (Stripe sandbox)
- [ ] Advanced analytics dashboard
- [ ] Multi-tenant architecture
- [ ] Full audit compliance module

---

## 👨‍💻 Author Notes

This project was designed to reflect production-level engineering standards used in enterprise environments, focusing on:

- Financial transaction systems
- Workflow automation platforms
- Cloud-native modernization initiatives

It prioritizes **scalability**, **maintainability**, and **domain-driven design** over superficial UI complexity.
