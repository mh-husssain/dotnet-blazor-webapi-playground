# C# & .NET Learning Project

A hands-on learning repository documenting my journey from frontend development into C# and .NET full-stack development.

## 🎯 Project Overview

This repository contains my practical learning exercises as I transition into C# and .NET development, focusing on microservices architecture and modern web development patterns.

### Technology Stack

**Backend:**
- C# / .NET 8.0
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- REST APIs
- Microservices architecture

**Frontend:**
- Blazor WebAssembly (C# for UI logic)
- UKIC Design Framework (UK government UI standards)

**Tools & Testing:**
- Swagger (API documentation)
- Postman / Insomnia (API testing)
- Git (multi-repo approach)

## 📁 Project Structure

```
SW Dev/
├── blazorwasm/          # Blazor WebAssembly frontend
│   ├── Pages/           # Razor components
│   ├── Layout/          # Layout components
│   └── wwwroot/         # Static assets
│
├── webapi/              # ASP.NET Core Web API backend
│   ├── Controllers/     # API endpoints
│   ├── Models/          # Data models & DTOs
│   └── Properties/      # Launch settings
│
├── global.json          # SDK version configuration
└── SW Dev.sln           # Solution file
```

## 🎓 Learning Journey

### Phase 1: C# & .NET Fundamentals ✅ (In Progress)
- C# basics (types, classes, interfaces)
- Dependency Injection
- .NET Web APIs (Controllers, Routing, Model binding)
- DTOs (Data Transfer Objects)
- Data Annotations & Validation
- Entity Framework Core
- PostgreSQL integration

### Phase 2: Microservices Concepts (Upcoming)
- Service boundaries & Single Responsibility
- Inter-service communication (HTTP/REST)
- Authentication between services
- Logging & error handling
- Independent deployment strategies

### Phase 3: Blazor Frontend (Upcoming)
- Blazor components (.razor)
- API calls from Blazor
- Form handling & validation
- UKIC Design System implementation
- Accessibility standards

### Phase 4: Tooling & Best Practices (Ongoing)
- Swagger for API documentation
- Postman for manual API testing
- Git multi-repo workflow
- Debugging request/response patterns

## 🚀 Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [PostgreSQL](https://www.postgresql.org/download/) (for database projects)

### Running the Projects

#### Backend API
```bash
cd webapi
dotnet restore
dotnet run
```
Access Swagger UI at: `https://localhost:<port>/swagger`

#### Frontend (Blazor)
```bash
cd blazorwasm
dotnet restore
dotnet run
```
Access the app at: `https://localhost:<port>`

## 📝 Learning Projects

### Project 0: Hello World API ✅
- Simple API endpoint: `/hello`
- Blazor button calls API
- Display response in UI
- **Goal:** Understand end-to-end API → UI flow

### Project 1: Task / Todo App (Upcoming)
**Backend:**
- CRUD endpoints
- DTO validation
- Database storage with EF Core

**Frontend:**
- List tasks
- Create/edit/delete tasks
- API key usage
- Form validation

## 🧠 Key Concepts

### Microservices Architecture
Each service follows these principles:
- **Single Responsibility:** One job per service
- **Independent Database:** Each service owns its data
- **API-First:** Services communicate via REST APIs
- **Autonomous Deployment:** Can be deployed independently

Example services in production systems:
- Authentication Service
- Audit Service
- File Management Service

### DTOs (Data Transfer Objects)
Understanding the difference between:
- **Database Models:** Internal data structure (entities)
- **API Request Models:** What clients send
- **API Response Models:** What clients receive

## 📚 Resources

- [Microsoft Learn: Build Web APIs with ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api)
- [Microsoft Learn: Create a Blazor App](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- [UKIC Design System](https://design-system.service.gov.uk/)
- [Entity Framework Core Documentation](https://learn.microsoft.com/en-us/ef/core/)

## 🔄 Development Workflow

1. **Day 1-2:** Microsoft Learn / Documentation
2. **Day 3-4:** Build small features
3. **Day 5:** Refactor & ask questions

## 🎯 Current Focus

- Setting up project structure
- Understanding .NET project templates (`dotnet new webapi`, `dotnet new blazorwasm`)
- Learning C# syntax and patterns
- Building first REST API endpoints

## 📈 Progress Tracking

- [x] Environment setup
- [x] Created solution structure
- [x] Initialized Git repository
- [ ] First API endpoint
- [ ] First Blazor component
- [ ] Database integration
- [ ] CRUD operations
- [ ] Authentication implementation

---

**Note:** This is a learning repository. Code may not follow production best practices initially but will evolve as understanding deepens.

*Last Updated: December 2025*
