# Employee Management API

## Overview

Employee Management API is an ASP.NET Core Web API application designed to manage employee information through RESTful endpoints.

The application follows a layered architecture to maintain separation of concerns, improve maintainability, and support scalability.

It integrates with Microsoft Azure services for database hosting, authentication, secrets management, and application deployment.

## Technologies Used

| Technology | Purpose |
|---|---|
| ASP.NET Core Web API | Backend API development |
| C# | Programming language |
| Entity Framework Core | ORM and database operations |
| SQL Server / Azure SQL | Database |
| Swagger / OpenAPI | API documentation and testing |
| Microsoft Entra ID | Authentication and authorization |
| Azure Key Vault | Secure secrets management |
| Azure App Service | API hosting |
| Managed Identity | Secure Azure service authentication |
| Git & GitHub | Source control |

## Architecture

The application follows a layered architecture.

EmployeeManagementAPI
│
├── EmployeeManagement.API
│   ├── Controllers
│   ├── Program.cs
│   └── Configuration
│
├── EmployeeManagement.Business
│   ├── Interfaces
│   └── Services
│
├── EmployeeManagement.DataAccess
│   ├── Context
│   ├── Repositories
│   └── Configurations
│
└── EmployeeManagement.Domain
    ├── Entities
    └── DTOs

### Layer Responsibilities

**1. API Layer**
- Exposes RESTful endpoints.
- Handles incoming HTTP requests.
- Implements authentication and authorization.
- Communicates with the Business layer.

**2. Business Layer**
- Contains business logic.
- Implements application services.
- Coordinates operations between API and Data Access layers.

**3. Data Access Layer**
- Handles database connectivity.
- Uses Entity Framework Core.
- Performs database operations.

**4. Domain Layer**
- Contains application entities.
- Defines DTOs and domain models.
- Maintains the core application structure.

## Employee Management Features

The API supports the following operations:

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/employees` | Retrieve all employees |
| POST | `/api/employees` | Add a new employee |
| PUT | `/api/employees/{id}` | Update employee details |
| PATCH | `/api/employees/{id}` | Partially update employee details |
| DELETE | `/api/employees/{id}` | Delete an employee |

### Employee Information

Each employee record contains:

- EmployeeId
- Name
- Email
- Department
- Skills

## Database

The application uses Microsoft SQL Server locally and Azure SQL Database in the Azure environment.

**Database:** EmployeeManagementDb

Entity Framework Core is used for database access and data management.

## Security and Authentication

The application integrates with Microsoft Entra ID to secure API endpoints.

Authentication is implemented using JWT Bearer tokens.

### Authentication Flow

1. The user signs in through the Blazor application.
2. Microsoft Entra ID authenticates the user.
3. An access token is acquired for the Employee Management API.
4. The Blazor application sends the token in the HTTP Authorization header.
5. The API validates the JWT token.
6. Authorized requests are processed.

The API uses delegated permissions with the following scope:

access_as_user
