# Student Management System

## Description
This is a Student Management System built using ASP.NET Core Web API. It allows users to perform CRUD operations on student data.

## Features
- Get all students
- Add new student
- Update student
- Delete student
- JWT Authentication

## Tech Stack
- ASP.NET Core Web API
- SQL Server
- Entity Framework Core
- JWT Authentication
- Swagger
- Logging (Serilog / Built-in)

## Test Credentials

For testing purposes, use:

- Username: admin
- Password: 12345

Note:
These are sample credentials created for evaluation only.

## Project Structure
- Controller Layer
- Service Layer
- Repository Layer

## Setup Instructions
1. Clone the repository
2. Open the project in Visual Studio or VS Code
3. Update the connection string in appsettings.json
4. Run the database
5. Run the project

## API Endpoints
- GET /api/StudentManagementSystem
- POST /api/StudentManagementSystem
- PUT /api/StudentManagementSystem/{id}
- DELETE /api/StudentManagementSystem/{id}

## API Endpoints
- GET https://localhost:7252/api/StudentManagementSystem
- POST https://localhost:7252/api/StudentManagementSystem
- PUT https://localhost:7252/api/StudentManagementSystem/{id}
- DELETE https://localhost:7252/api/StudentManagementSystem/{id}

## Authentication
- Generate JWT token using login API
- Add token in Authorization header: <your_token>

## Database
Student table fields:
- Id
- Name
- Email
- Age
- Course
- CreatedDate

## Swagger
Run the project and open:
https://localhost:7252/swagger

## Logging & Exception Handling
- Global exception handling using middleware
- Logging implemented using Serilog / built-in logging

## Author
Sneha Ghosh