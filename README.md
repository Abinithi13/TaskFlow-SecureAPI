# TaskFlow – Secure and Versioned Task Management API

TaskFlow is a task management API that I built as part of my second project assignment. The main idea was to create a simple way to manage tasks and projects while learning how authentication, authorization, and API versioning work in a real application.

While building this project, I worked with ASP.NET Core, C#, and SQL Server. I also focused on keeping the code organised by separating controllers, services, models, and DTOs.

## What can you do with TaskFlow?

- Create an account and log in securely using JWT authentication.
- Manage tasks and projects through REST API endpoints.
- View tasks, projects, categories, and statuses after logging in.
- Restrict certain operations based on user roles.
- Validate incoming data before processing requests.
- Access versioned API endpoints.
- Handle errors through custom middleware.

## Technologies used

- **Backend:** C# and ASP.NET Core Web API
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core
- **Authentication:** JWT
- **API documentation:** Swagger / OpenAPI
- **Version control:** Git and GitHub
- **Development environment:** Visual Studio Code

## Authentication and access control

TaskFlow has two roles: **Admin** and **User**.

| Feature | Admin | User |
|---|---|---|
| View tasks | Yes | Yes |
| View projects | Yes | Yes |
| Create tasks | Yes | No |
| Update tasks | Yes | No |
| Delete tasks | Yes | No |
| Manage projects | Yes | No |

Users need to log in to access protected endpoints. The API generates a JWT token after successful login, which is then used to access authorised resources.

## API versioning

The API currently uses version 1.0. Version information is included in the endpoint URL.

Example:

```http
GET http://localhost:5000/api/v1/tasks
GET http://localhost:5000/api/v1/projects
```

The API also supports the `X-Api-Version` header as an additional version reader.

## Project structure

```text
TaskFlow-SecureAPI/
│
├── Backend/
│   └── TaskFlow.API/
│       ├── Controllers/
│       ├── Data/
│       ├── DTOs/
│       ├── Middleware/
│       ├── Models/
│       ├── Services/
│       ├── Program.cs
│       └── appsettings.json
│
├── Database/
│   ├── 01_CreateDatabaseAndTables.sql
│   └── 02_ViewsProceduresIndexes.sql
│
├── Screenshots/
│
├── .gitignore
└── README.md
```

## Running the project locally

### 1. Clone the repository

```bash
git clone https://github.com/Abinithi13/TaskFlow-SecureAPI.git
```

### 2. Set up the database

- Open SQL Server Management Studio.
- Run `01_CreateDatabaseAndTables.sql`.
- Then run `02_ViewsProceduresIndexes.sql`.
- Make sure the database `TaskFlowSecureDb` is created.

### 3. Configure the application

Open the project folder:

```bash
cd Backend/TaskFlow.API
```

Update the connection string in `appsettings.json` to match your SQL Server instance.

Configure the JWT key and admin account details using .NET User Secrets. These values should not be committed to GitHub.

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "YOUR_SECURE_SECRET_KEY"
dotnet user-secrets set "AdminSetup:Username" "admin"
dotnet user-secrets set "AdminSetup:Email" "admin@example.com"
dotnet user-secrets set "AdminSetup:Password" "YOUR_ADMIN_PASSWORD"
```

### 4. Run the application

```bash
dotnet restore
dotnet run
```

Open Swagger in your browser:

```text
http://localhost:5000/swagger
```

You can use Swagger to register, log in, copy the JWT token, and try the available endpoints.

## Main API endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/v1/auth/register` | Register a new user |
| POST | `/api/v1/auth/login` | Log in |
| GET | `/api/v1/tasks` | View tasks |
| POST | `/api/v1/tasks` | Create a task |
| GET | `/api/v1/projects` | View projects |
| POST | `/api/v1/projects` | Create a project |
| GET | `/api/v1/categories` | View categories |
| GET | `/api/v1/statuses` | View statuses |

Task and project update/delete endpoints are also available. Write operations are restricted to Admin users.

## A few things I verified

During development, I tested the API using Swagger.

- A registered User was able to access protected GET endpoints.
- An Admin was able to create a project successfully.
- A normal User received `403 Forbidden` when trying to create a project.

These tests helped me check that the role-based access rules were working as expected.

## Screenshots

I'll add screenshots from my Swagger testing here.

<!-- Add your actual screenshot links below after uploading the images to the Screenshots folder. -->

## GitHub Copilot

I used GitHub Copilot during development to review my project and identify areas for improvement.

During the review of `ProjectService.cs`, Copilot suggested:

- Centralising the mapping between Project entities and ProjectReadDto.
- Using `AsNoTracking()` for read-only database queries.

After reviewing the suggestions, I applied these changes without affecting the existing API functionality. I also built the project successfully and received zero warnings and errors.

## Demo

**Demo video:** [Add your demo video link here]

## What I learned

This project gave me practical experience with building a secured REST API rather than just creating basic CRUD operations.

I got to work with JWT authentication, role-based authorisation, API versioning, validation, middleware, and database integration. I also got a better understanding of how to organise a backend project and test API behaviour using Swagger.

There are still improvements I would like to make in the future, but this project helped me understand how these concepts fit together in an actual application.

---

**Repository:** [TaskFlow-SecureAPI](https://github.com/Abinithi13/TaskFlow-SecureAPI)