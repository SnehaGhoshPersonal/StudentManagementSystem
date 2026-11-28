# Student Management System

## Description

Student Management System is a web application built using ASP.NET Core Web API. It allows users to manage student records through RESTful APIs with JWT-based authentication.

## Features

- Get all students
- Add new students
- Update student details
- Delete students
- JWT Authentication and Authorization
- Repository Pattern
- Service Layer
- Global Exception Handling
- Application Logging

## Tech Stack

- **Backend:** ASP.NET Core Web API (.NET 8)
- **Language:** C#
- **Database:** SQL Server
- **ORM:** Entity Framework Core
- **Authentication:** JWT Bearer Authentication
- **API Documentation:** Swagger / OpenAPI
- **Logging:** Serilog / Built-in Logging

## Prerequisites

- .NET 8 SDK
- SQL Server / SQL Server LocalDB
- Visual Studio 2022 or VS Code

## Test Credentials

For evaluation purposes, sample login credentials are configured for testing.

- **Username:** admin
- **Password:** 12345

*Note: These are sample credentials for evaluation purposes only. Do not use them in production.*

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/SnehaGhoshPersonal/StudentManagementSystem.git
cd StudentManagement
```

### 2. Configure Environment Variables

Configure the following environment variables for JWT authentication.

**Windows (Command Prompt):**

```cmd
setx jwt__Key "your-secret-key"
setx jwt__Issuer "your-issuer"
setx jwt__Audience "your-audience"
```

**Linux/macOS (Bash):**

```bash
export jwt__Key="your-secret-key"
export jwt__Issuer="your-issuer"
export jwt__Audience="your-audience"
```

Replace the placeholder values with your actual configuration.

**Note:**
- Restart Visual Studio or your terminal after setting environment variables on Windows.
- Never commit actual JWT keys or other sensitive credentials to GitHub.
- The environment variable names must match the configuration keys used in the application.

### 3. Configure Database

Update the connection string in `appsettings.json` according to your SQL Server configuration.

### 4. Run the Application

Open the solution in Visual Studio or VS Code and run the API project.

Alternatively, use the .NET CLI:

```bash
dotnet restore
dotnet run
```

### 5. Access Swagger

Once the application is running, open:

https://localhost:7252/swagger

## API Endpoints

Base URL: `https://localhost:7252`

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/StudentManagementSystem` | Get all students |
| POST | `/api/StudentManagementSystem` | Add a new student |
| PUT | `/api/StudentManagementSystem/{id}` | Update student details |
| DELETE | `/api/StudentManagementSystem/{id}` | Delete a student |

## Authentication

1. Generate a JWT access token using the login API.
2. Copy the generated token.
3. In Swagger, click **Authorize**.
4. Enter the token using the Bearer authentication scheme.

Example Authorization header:

```http
Authorization: Bearer <your-access-token>
```

Protected API endpoints require a valid JWT token.

## Database

The Student table contains the following fields:

- Id
- Name
- Email
- Age
- Course
- CreatedDate

## Project Structure

The application follows a layered architecture:

- **Controller Layer:** Handles incoming HTTP requests.
- **Service Layer:** Contains business logic.
- **Repository Layer:** Handles database operations.

## Logging & Exception Handling

- Global exception handling implemented using custom middleware.
- Application logging implemented using Serilog / Built-in Logging.

## Author

Sneha Ghosh