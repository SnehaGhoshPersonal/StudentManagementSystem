# Student Management System - UI (Angular)

## Description
This is the frontend application built using Angular for the Student Management System. It interacts with the ASP.NET Core Web API to perform CRUD operations on student data.

## Features
- View all students
- Add new student
- Update student details
- Delete student
- API integration with backend
- Basic UI for user interaction

## Tech Stack
- Angular
- TypeScript
- HTML, CSS
- Bootstrap (if used)
- HTTP Client (for API calls)

## Prerequisites
- Node.js installed
- Angular CLI installed

## Setup Instructions
1. Clone the repository
2. Navigate to the UI project folder
3. Install dependencies:
   npm install
4. Run the application:
   ng serve
5. Open browser:
   http://localhost:4200

## API Configuration
- Update the API base URL in environment.ts file:
  Example:
  http://localhost:7252/api/StudentManagementSystem
- Note:The endpoint uses ASP.NET Core default routing where the word "Controller" is automatically removed from the controller name.

## Project Structure
- Components (UI logic)
- Services (API calls)
- Models (data structure)

## How it Works
- Angular UI sends HTTP requests to the backend API
- API processes the request and returns response
- UI displays the data to the user

## Author
Sneha Ghosh