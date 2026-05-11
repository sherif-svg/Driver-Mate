# DriveMate - Enterprise Car Service Platform

DriveMate is a comprehensive backend solution designed for automotive service management and AI-driven vehicle diagnostics. Built with **ASP.NET Core 8.0**, the project emphasizes scalability and maintainability through modern architectural patterns.

## 🏗 Architecture & Patterns
This project follows **Clean Architecture** principles to ensure a decoupled and testable codebase:
- **Domain & Application Layers:** Contains business logic and interfaces, independent of external frameworks.
- **Infrastructure Layer:** Handles data persistence via **Entity Framework Core** and SQL Server.
- **API Layer:** ASP.NET Core Web API acting as the entry point for clients.
- **CQRS Pattern:** Implemented using **MediatR** to separate read and write operations.

## 🛠 Tech Stack
- **Framework:** .NET 8.0 (C#)
- **Database:** Microsoft SQL Server
- **Authentication:** JWT Bearer tokens & ASP.NET Core Identity
- **Logging:** Structured logging with **Serilog** (Console & File Sinks)
- **Validation:** **FluentValidation** for consistent request handling
- **Mapping:** **AutoMapper** for efficient DTO-to-entity transitions
- **API Documentation:** Swagger/OpenAPI

## 🚀 Key Features
- **Secure Auth:** Multi-factor ready JWT authentication and user management.
- **Diagnostic Engine:** Integrated AI sound analysis for automated engine fault detection.
- **Validation Pipeline:** Automated request validation using MediatR behaviors.
- **Global Error Handling:** Centralized middleware for consistent API responses.

## 🚦 Getting Started
1. Clone the repository: `git clone https://github.com/sherif-svg/driver-mate.git`
2. Update the connection string in `appsettings.json`.
3. Run `dotnet ef database update` to apply migrations.
4. Hit `F5` or `dotnet run` to launch the Swagger UI.
