# Ask Me – Anonymous Q&A Platform

A production-ready anonymous Q&A platform built with modern full-stack architecture, featuring secure authentication, content moderation, and comprehensive security auditing.

**[Live Demo](https://ask-me98.vercel.app/) | [GitHub Repository](https://github.com/Amr982023/Ask-Me)**

---

## 🎯 Overview

Ask Me is a Sarahah/Ask.fm-style platform that enables users to create public profiles and receive anonymous or identified questions. The platform emphasizes security, scalability, and maintainability through Clean Architecture and database-level enforcement of business rules.

### Key Features

- **Public User Profiles** – Shareable profile pages with question feed
- **Anonymous & Identified Questions** – Flexible submission modes with optional user identification
- **Community Engagement** – Upvoting system to highlight popular questions
- **Admin Moderation** – Comprehensive admin dashboard for content review and user management
- **Security Audit Trail** – Metadata capture and logging for every interaction, enabling abuse investigation
- **Soft Delete & History** – Deleted content remains in audit logs for compliance and traceability

---

## 🏗️ Architecture

**Approved dependency exception:** `AskMe.API` directly references `AskMe.Infrastructure` only at the composition root (`Program.cs`) to register Infrastructure and run the existing startup migration step. This keeps Visual Studio Web Deploy and startup behavior unchanged. Controllers consume Application service interfaces. Application services use the Domain Unit of Work, while Infrastructure owns EF Core.

The platform follows **Clean Architecture** principles with a **modular monolith** design:

```
src/
├── AskMe.Domain/              # Entities, domain rules, repository interfaces, projections
├── AskMe.Application/         # Request/response DTOs, service interfaces and implementations
├── AskMe.Infrastructure/      # EF Core data, repositories, external service adapters
└── AskMe.API/                 # REST API controllers, middleware

frontend/
├── src/
│   ├── components/            # React components
│   ├── pages/                 # Page routes
│   └── services/              # API client services
├── tailwind.config.js         # Tailwind CSS configuration
└── vite.config.ts             # Vite build configuration
```

### Technology Stack

| Layer | Technology |
|-------|-----------|
| **Backend** | .NET 8, C#, ASP.NET Core |
| **Frontend** | React, TypeScript, Vite, Tailwind CSS |
| **Database** | PostgreSQL (Neon serverless) |
| **Authentication** | JWT with BCrypt password hashing |
| **Deployment** | Vercel (frontend), MonsterASP (backend) |

---

## 🔐 Security & Business Logic

### Database-Level Enforcement
- **Voting Uniqueness** – `UNIQUE(QuestionId, IpAddress)` constraint prevents duplicate votes
- **Soft Deletes** – `Question.IsDeleted` flag preserves audit history
- **Feed Ordering** – Composite index on `(VoteCount DESC, CreatedAt DESC)` ensures performant, server-side ordering

### Security Metadata
Every question is captured with:
- IP address (anonymous or identified)
- Timestamp
- User agent
- Device fingerprint
- Metadata stored separately from public APIs
- Accessible only via `/api/admin/questions/{id}/security`
- Automatic audit logging on every read

### Authentication & Authorization
- **Custom JWT** – Token-based authentication with issuer/audience validation
- **BCrypt Hashing** – Industry-standard password hashing (no plaintext storage)
- **Server-Side Enforcement** – All authorization checks happen server-side; frontend is never trusted

---

## 🚀 Getting Started

### Prerequisites

- **.NET 8 SDK** ([download](https://dotnet.microsoft.com/download))
- **Node.js 18+** ([download](https://nodejs.org/))
- **Neon Postgres Database** ([sign up free](https://neon.tech))

### Backend Setup

```bash
cd src/AskMe.API

# Initialize and configure secrets (local development only)
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Host=your-neon-host.neon.tech;Database=askme;Username=...;Password=...;SslMode=Require"
dotnet user-secrets set "Jwt:Secret" "your-secret-key-here"
dotnet user-secrets set "Jwt:Issuer" "ask-me"
dotnet user-secrets set "Jwt:Audience" "ask-me-app"

# Frontend origin (for CORS)
dotnet user-secrets set "AllowedFrontendOrigin" "http://localhost:5173"

# Restore dependencies and run
cd ../..
dotnet restore
dotnet run --project src/AskMe.API
```

The API will:
- Apply database migrations automatically
- Run on `http://localhost:5000`
- Serve Swagger API docs at `/swagger`

### Frontend Setup

```bash
cd frontend

# Copy environment template
cp .env.example .env
# Set VITE_API_BASE_URL if your API isn't on localhost:5000

# Install and run
npm install
npm run dev
```

Visit `http://localhost:5173`

---

## 🌐 Deployment

### Frontend → Vercel

1. Import `frontend/` directory
2. Select "Vite" as framework preset
3. Set environment variable:
   ```
   VITE_API_BASE_URL=https://your-api-domain.com/api
   ```
4. Deploy

### Backend → MonsterASP

1. Sign up at [MonsterASP](https://www.monsterasp.com/)
2. Create new ASP.NET hosting account
3. Upload your application files or connect GitHub repository
4. Set environment variables in hosting control panel:
   ```
   ConnectionStrings__DefaultConnection=...
   Jwt__Secret=...
   Jwt__Issuer=ask-me
   Jwt__Audience=ask-me-app
   AllowedFrontendOrigin=https://your-frontend.vercel.app
   ```
5. Deploy using their deployment tools or FTP
6. Application will be accessible at your assigned domain

MonsterASP provides reliable ASP.NET Core hosting with no cold starts – ideal for production use.

### Database → Neon

1. Create free Postgres database on [Neon](https://neon.tech)
2. Copy connection string to backend environment variables
3. Migrations run automatically on startup

---

## 📊 API Overview

### Authentication
```bash
POST /api/auth/register
POST /api/auth/login
POST /api/auth/refresh
```

### Questions
```bash
GET  /api/questions/feed           # Paginated, ordered feed (public)
POST /api/questions                # Submit new question
GET  /api/questions/{id}           # Question details
PUT  /api/questions/{id}           # Update (owner only)
DELETE /api/questions/{id}         # Soft delete (owner only)
POST /api/questions/{id}/vote      # Upvote question
```

### Admin
```bash
GET /api/admin/questions/{id}/security    # Security metadata + audit logs
GET /api/admin/questions                  # Moderation queue
DELETE /api/admin/questions/{id}          # Hard delete (admin only)
```

Full API documentation available at `/swagger` in Development mode.

---

## 🧪 Testing

### Backend
```bash
dotnet test src/AskMe.Tests
```

### Frontend
```bash
cd frontend
npm run test
```

---

## 📝 What's Deferred

The following features are intentionally deferred but the architecture supports them:

- **Notifications** – Email/push notifications (interface `INotificationService` ready)
- **Search** – Full-text search on questions
- **Analytics** – User engagement metrics and reporting
- **Microservices** – Separate services for notifications, etc.

Separation of concerns (Application layer interfaces, dependency injection) enables these additions without core rewrites.

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/your-feature`)
3. Commit changes (`git commit -m "Add your feature"`)
4. Push to branch (`git push origin feature/your-feature`)
5. Open a Pull Request

---

## 📄 License

This project is licensed under the MIT License – see [LICENSE](LICENSE) file for details.

---

## 📧 Support

For questions, issues, or feedback:
- **Email:** amr982011@gmail.com
- **GitHub Issues:** [Open an issue](https://github.com/Amr982023/Ask-Me/issues)
- **LinkedIn:** [Amr Elbehedy](https://www.linkedin.com/in/amr-elbehedy-0568a31b3/)

---

## 🙏 Acknowledgments

- [Neon](https://neon.tech) – Serverless PostgreSQL
- [Vercel](https://vercel.com) – Frontend hosting
- [MonsterASP](https://www.monsterasp.com/) – ASP.NET Core hosting
