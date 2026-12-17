# Hanishelf

**Hanishelf** is a web-based inventory and warehouse management system developed with C# and ASP.NET Core Web API.

The project aims to help businesses manage their products, categories, warehouses, stock movements, and orders through a centralized system.

Hanishelf is designed as a multi-tenant application, allowing different companies to manage their own data independently.

## Technologies

- C#
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- SQL Server
- Docker

## Architecture

The project follows a layered architecture:

```text
Hanishelf
├── Hanishelf.API
├── Hanishelf.Business
├── Hanishelf.DataAccess
└── Hanishelf.Entities
```

- **API:** Handles HTTP requests and responses.
- **Business:** Contains business logic and application rules.
- **DataAccess:** Handles database operations using Entity Framework Core.
- **Entities:** Contains entity models and data transfer objects (DTOs).

## Planned Features

- Company registration and user authentication
- Role-based authorization (Admin, Manager, Employee)
- Product and category management
- Warehouse management
- Stock tracking and stock movements
- Order management
- Company-based data isolation

## Database

Hanishelf uses SQL Server with Entity Framework Core and the Code First approach.

Database schema changes are managed through EF Core migrations.

## Project Status

**In Development**

The initial solution structure, entity models, database context, SQL Server connection, and initial database migration have been completed.

Core application features are being developed incrementally.

## Purpose

Hanishelf is a personal portfolio project built to strengthen backend development skills, explore layered architecture, and gain practical experience with ASP.NET Core Web API and Entity Framework Core.
