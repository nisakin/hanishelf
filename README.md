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

- **API:** Handles HTTP requests and responses through controllers.
- **Business:** Contains business logic, services and DTOs.
- **DataAccess:** Handles database operations using Entity Framework Core.
- **Entities:** Contains database entity models.

## Implemented Features

- Company registration

- Automatic Admin account creation for the first registered user

- Password hashing using ASP.NET Core Identity's PasswordHasher

- Duplicate email checking

- Company and user data persistence using Entity Framework Core

- REST API endpoint for company registration

- Swagger integration and API testing

## Planned Features

- User login and JWT authentication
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

The company registration functionality has been implemented and successfully tested through Swagger.

Core application features are being developed incrementally.

## Purpose

Hanishelf is a personal portfolio project built to strengthen backend development skills, explore layered architecture, and gain practical experience with ASP.NET Core Web API and Entity Framework Core.
