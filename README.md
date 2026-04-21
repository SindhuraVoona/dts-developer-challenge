# DTS Developer Challenge

A .NET 6.0 Web API project for managing tasks.

## Project Structure

```
DtsDeveloperChallenge/
├── DtsDeveloperChallenge.API/          # Web API project
│   ├── Controllers/
│   │   └── TasksController.cs           # API endpoints
│   ├── Models/
│   │   ├── TaskItem.cs                  # Task data model
│   │   └── StatusUpdateRequest.cs       # Status update request DTO
│   ├── Repositories/
│   │   ├── ITaskRepository.cs           # Data access interface
│   │   └── TaskRepository.cs            # Data access implementation
│   ├── Services/
│   │   ├── ITaskService.cs              # Service interface
│   │   └── TaskService.cs               # Business logic layer
│   ├── Program.cs                       # Configuration and DI setup
│   └── DtsDeveloperChallenge.csproj
├── DtsDeveloperChallenge.Tests/         # Unit Tests
│   ├── TaskServiceTests.cs
│   └── DtsDeveloperChallenge.Tests.csproj
├── DtsDeveloperChallenge.UI/            # Static UI (HTML/JS/CSS)
│   ├── index.html
│   ├── app.js
│   └── styles.css
├── DtsDeveloperChallenge.sln            # Solution file
├── run-dev.sh                           # Run API + UI together
└── README.md
```

## Architecture

The application follows a layered architecture pattern:

- **Controllers**: Handle HTTP requests and responses
- **Services**: Contain business logic and orchestration
- **Repositories**: Handle data access and persistence
- **Models**: Define data structures
- **Data**: EF Core `DbContext` and database configuration

The repository pattern provides abstraction for data access. The current implementation uses SQLite via Entity Framework Core.

## Getting Started

### Prerequisites

- .NET 6.0 SDK or later
- Visual Studio / Visual Studio Code (optional)

### Build

```bash
dotnet build
```

### Run

#### Option 1: API + UI (recommended)

```bash
./run-dev.sh
```

- API: `http://localhost:5077`
- UI: `http://localhost:5500`

#### Option 2: API only

```bash
cd DtsDeveloperChallenge.API
dotnet run
```

The API will be available at `https://localhost:7105` (HTTPS) or `http://localhost:5077` (HTTP).

### Database

The API uses SQLite for persistence. The database file is created automatically on first run:

- `tasks.db` (in the API project directory)

### Test

```bash
dotnet test
```

## API Endpoints

- `GET /api/tasks` - Retrieve all tasks
- `GET /api/tasks/{id}` - Retrieve a task by ID
- `POST /api/tasks` - Create a new task
- `PUT /api/tasks/{id}` - Update a task (all properties)
- `PATCH /api/tasks/{id}/status` - Update task status only
- `DELETE /api/tasks/{id}` - Delete a task

## Task Model

```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "title": "Complete project",
  "description": "Finish the developer challenge",
  "status": "In Progress",
  "dueDate": "2024-12-31T23:59:59Z"
}
```

### Task Properties

- **id** (Guid): Unique identifier for the task
- **title** (string, required): Task title
- **description** (string, optional): Task description
- **status** (string): Task status - defaults to "Pending"
- **dueDate** (DateTime): Task due date and time

## Validation & Error Handling

- Model validation via data annotations (`Title`, `Status`, `DueDate` required)
- Status validation (`Pending`, `In Progress`, `Completed`)
- Returns `400 Bad Request` with a clear error message for invalid inputs

## API Usage Examples

### Create a Task
```bash
curl -X POST http://localhost:5077/api/tasks \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Complete report",
    "description": "Finish quarterly report",
    "status": "Pending",
    "dueDate": "2024-12-31T17:00:00Z"
  }'
```

### Get All Tasks
```bash
curl http://localhost:5077/api/tasks
```

### Get a Specific Task
```bash
curl http://localhost:5077/api/tasks/{id}
```

### Update a Task
```bash
curl -X PUT http://localhost:5077/api/tasks/{id} \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Updated title",
    "description": "Updated description",
    "status": "In Progress",
    "dueDate": "2024-12-31T17:00:00Z"
  }'
```

### Update Task Status
```bash
curl -X PATCH http://localhost:5077/api/tasks/{id}/status \
  -H "Content-Type: application/json" \
  -d '{"status": "Completed"}'
```

### Delete a Task
```bash
curl -X DELETE http://localhost:5077/api/tasks/{id}
```

## Features

- ✅ Full CRUD operations for tasks
- ✅ Async/await patterns
- ✅ Dependency injection
- ✅ Unit tests with xUnit and Moq
- ✅ Swagger API documentation

## Development

The project uses the following technologies:

- ASP.NET Core 6.0
- xUnit for testing
- Moq for mocking
- Swagger/OpenAPI for API documentation
