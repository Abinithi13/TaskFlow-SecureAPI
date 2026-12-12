# TaskFlow – Task and Work Item Management Portal

## About the Project

TaskFlow is a full-stack web application I developed as part of my learning journey in software development.

The main idea behind this project is to make task management simple and organized. Users can create tasks, update them, delete them, search for specific tasks and filter them based on categories and statuses.

The application also includes a dashboard that gives an overview of task progress.

While developing TaskFlow, I got hands-on experience with backend development, database management, API integration and frontend development.

## Technologies Used

- **Backend:** C#, ASP.NET Core 10 Web API
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core 10
- **Frontend:** HTML, CSS and JavaScript
- **API Testing:** Swagger UI
- **Tools:** Visual Studio Code, SQL Server Management Studio (SSMS), Git and GitHub

## Features

- Create, view, update and delete tasks.
- Manage task categories and statuses.
- Search tasks using their title or description.
- Filter tasks by category and status.
- Sort tasks by title, due date and creation date.
- Dashboard showing total, pending, in-progress and completed tasks.
- SQL Server database with related tables and foreign key relationships.
- SQL view, stored procedure and database index.
- LINQ queries for searching, filtering, sorting and grouping.
- Asynchronous database operations using async/await.
- Input validation and centralized exception handling.
- Responsive frontend connected to the backend API.

## Project Structure

```text
TaskFlow/
│
├── Backend/
│   └── TaskFlow.API/
│       ├── Controllers/
│       ├── Data/
│       ├── DTOs/
│       ├── Middleware/
│       ├── Models/
│       ├── Program.cs
│       └── appsettings.json
│
├── Database/
│   ├── 01_CreateDatabaseAndTables.sql
│   └── 02_ViewsProceduresIndexes.sql
│
├── Frontend/
│   ├── index.html
│   ├── style.css
│   └── script.js
│
├── Screenshots/
│   ├── create task.png
│   ├── dashboard.png
│   ├── search and filter.png
│   ├── swagger UI.png
│   └── SQL Server.png
│
├── README.md
├── .gitignore
└── GIT_WORKFLOW.md
```

## Getting Started

Follow these steps to run the project on your local machine.

### Prerequisites

Before starting, make sure you have installed:

- .NET 10 SDK
- Microsoft SQL Server (Express or Developer edition)
- SQL Server Management Studio (SSMS)
- Visual Studio Code
- A modern web browser
- Git (optional, for version control)

### 1. Database Setup

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Open `Database/01_CreateDatabaseAndTables.sql` and execute it.
4. Open `Database/02_ViewsProceduresIndexes.sql` and execute it.
5. Update the connection string in `Backend/TaskFlow.API/appsettings.json` according to your SQL Server instance.

Example connection string:

```text
Server=YOUR_SERVER_NAME;Database=TaskFlowDb;Trusted_Connection=True;TrustServerCertificate=True;
```

For SQL Express, the server name may look like:

```text
Server=localhost\\SQLEXPRESS;Database=TaskFlowDb;Trusted_Connection=True;TrustServerCertificate=True;
```

### 2. Run the Backend

Open a terminal in the `Backend/TaskFlow.API` folder and execute:

```bash
dotnet restore
dotnet run --urls http://localhost:5000
```

Keep the terminal running while using the application.

### 3. Open the Frontend

Open the following URL in your browser:

```text
http://localhost:5000
```

The application serves the frontend directly through ASP.NET Core.

### 4. Test the API Using Swagger

Open:

```text
http://localhost:5000/swagger
```

Swagger UI allows you to test the available API endpoints and check their responses.

## API Endpoints

### Task Management

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tasks` | Get all tasks, with search, filters and sorting |
| GET | `/api/tasks/{id}` | Get a task by ID |
| POST | `/api/tasks` | Create a new task |
| PUT | `/api/tasks/{id}` | Update an existing task |
| DELETE | `/api/tasks/{id}` | Delete a task |
| GET | `/api/tasks/dashboard` | Get dashboard statistics |
| GET | `/api/tasks/by-status/{statusId}` | Get tasks using the SQL stored procedure |

### Category Management

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/categories` | Get all categories |
| POST | `/api/categories` | Create a category |
| PUT | `/api/categories/{id}` | Update a category |
| DELETE | `/api/categories/{id}` | Delete a category |

### Status Management

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/statuses` | Get all statuses |
| POST | `/api/statuses` | Create a status |
| PUT | `/api/statuses/{id}` | Update a status |
| DELETE | `/api/statuses/{id}` | Delete a status |

### Sample JSON Request

The following is an example request body for creating a task:

```json
{
  "title": "Complete API integration",
  "description": "Connect the frontend to the task API",
  "categoryId": 1,
  "statusId": 1,
  "dueDate": "2026-12-20T00:00:00"
}
```

## Screenshots

Here are some screenshots of the application and its different features.

### 1. TaskFlow Dashboard

![TaskFlow Dashboard](Screenshots/dashboard.png)

### 2. Create Task

![Create Task](Screenshots/create%20task.png)

### 3. Search and Filter

![Search and Filter](Screenshots/search%20and%20filter.png)

### 4. Swagger UI

![Swagger UI](Screenshots/swagger%20UI.png)

### 5. SQL Server Database

![SQL Server Database](Screenshots/SQL%20Server.png)

## Demo Video

Watch the project demonstration here:

[TaskFlow - Project Demo](https://youtu.be/jZE4062K2Eo)

## Database Components

The project uses SQL Server to store and manage application data.

The database includes:

- **Tasks:** Stores task details such as title, description, category, status and due date.
- **Categories:** Stores the available task categories.
- **Statuses:** Stores the available task statuses.
- **vw_TaskDetails:** A SQL view that combines task details with category and status information.
- **usp_GetTasksByStatus:** A stored procedure used to retrieve tasks based on their status.
- **IX_Tasks_Status_DueDate:** An index created to support queries involving task status and due date.

## Git and Version Control

Git was used to manage the project source code and track development changes.

The project follows a feature-branch approach, where separate branches can be used for individual features before merging them into the main branch.

Example commands:

```bash
git checkout -b feature/task-crud
git add .
git commit -m "feat: implement task CRUD API"

git checkout main
git merge feature/task-crud
```

For collaborative development, feature branches can be pushed to GitHub and merged through pull requests.

Additional details are available in `GIT_WORKFLOW.md`.

## Future Improvements

There are several features I would like to explore and add in the future:

- User authentication and authorization.
- Automated testing.
- Task reminders and notifications.
- Audit logging.
- Cloud deployment.

## Note

TaskFlow is a learning project developed to improve my practical understanding of full-stack development. It is currently intended for educational and demonstration purposes and is not yet configured as a production-ready multi-user application.
