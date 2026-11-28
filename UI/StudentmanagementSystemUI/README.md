# Student Management System – Backend API

## Description

The backend of the Student Management System is developed using ASP.NET Core Web API (.NET 8). It provides RESTful APIs for managing student records with JWT-based authentication and authorization.

## Features

- Student CRUD operations
- JWT Authentication and Authorization
- Entity Framework Core for database operations
- SQL Server / LocalDB integration
- Repository Pattern
- Service Layer
- Global Exception Handling using Middleware
- Application Logging

## Tech Stack

- C#
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core 8
- SQL Server
- JWT Bearer Authentication
- Serilog / Built-in Logging
- Swagger / OpenAPI

## Prerequisites

- .NET 8 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 or VS Code

## Getting Started

### 1. Navigate to the API Directory

```bash
cd API/Student_Management_System
```

### 2. Configure Environment Variables

Configure the following environment variables for JWT authentication.

**Windows (Command Prompt):**

```cmd
setx JWT__Key "your-secret-key"
setx JWT__Issuer "your-issuer"
setx JWT__Audience "your-audience"
```

**Linux/macOS (Bash):**

```bash
export JWT__Key="your-secret-key"
export JWT__Issuer="your-issuer"
export JWT__Audience="your-audience"
```

Restart your terminal or Visual Studio after setting environment variables on Windows.

Never commit actual JWT secrets or credentials to GitHub.

### 3. Configure Database

Update the connection string in `appsettings.json` according to your SQL Server configuration.

### 4. Restore Dependencies

```bash
dotnet restore
```

### 5. Run the Application

```bash
dotnet run
```

### 6. Access Swagger

Open the following URL after starting the API:

https://localhost:7252/swagger

## API Endpoints

Base URL: `https://localhost:7252`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/StudentManagementSystem` | Get all students |
| POST | `/api/StudentManagementSystem` | Add a student |
| PUT | `/api/StudentManagementSystem/{id}` | Update a student |
| DELETE | `/api/StudentManagementSystem/{id}` | Delete a student |

## Authentication

- Generate a JWT token using the login API.
- Use the generated token to access protected endpoints.
- Include the token in the Authorization header.

```http
Authorization: Bearer <your-access-token>
```

## Author

Sneha Ghosh