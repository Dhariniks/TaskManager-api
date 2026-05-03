# Task Manager API

Backend REST API for Task and Team Manager application.

## Tech Stack
- C# and ASP.NET Core 8
- MySQL database
- Entity Framework Core
- JWT Authentication
- BCrypt Password Hashing
- Swagger API Documentation

## Features
- User Register and Login with JWT token
- Create, Read, Update, Delete Tasks
- Filter tasks by Status, Priority, Project
- Change task status instantly
- Add comments to tasks
- Create and Delete Projects
- Dashboard with task counts

## API Endpoints

### Auth
- POST /api/auth/register
- POST /api/auth/login

### Tasks
- GET /api/tasks
- GET /api/tasks/{id}
- POST /api/tasks
- PUT /api/tasks/{id}
- DELETE /api/tasks/{id}
- PATCH /api/tasks/{id}/status
- GET /api/tasks/{id}/comments
- POST /api/tasks/{id}/comments
- GET /api/tasks/dashboard

### Projects
- GET /api/projects
- POST /api/projects
- DELETE /api/projects/{id}

## How to Run
1. Install .NET 8 and MySQL
2. Update password in appsettings.json
3. Run: dotnet run
4. Open: http://localhost:5112/swagger

## Frontend
https://github.com/Dhariniks/taskManager-web