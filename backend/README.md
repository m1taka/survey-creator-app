# Survey Creator - .NET Backend

A RESTful API built with .NET 8, C#, and Domain-Driven Design (DDD) architecture for managing surveys.

## Architecture

The backend follows **Domain-Driven Design (DDD)** principles with clean architecture:

```
SurveyApi/
├── Domain/                 # Core business logic
│   ├── Entities/          # Survey, Question entities
│   ├── ValueObjects/      # Value objects with validation
│   ├── Enums/             # SurveyStatus, QuestionType
│   ├── Repositories/      # Repository interfaces
│   └── Common/            # Base classes
├── Application/           # Application logic
│   ├── Commands/          # CQRS Command handlers
│   ├── Queries/           # CQRS Query handlers
│   ├── DTOs/              # Data Transfer Objects
│   ├── Mappings/          # Entity-DTO mappings
│   └── Validators/        # FluentValidation validators
├── Infrastructure/        # External concerns
│   ├── Persistence/       # EF Core DbContext
│   └── Repositories/      # Repository implementations
└── Controllers/           # REST API endpoints
```

## Tech Stack

- **.NET 8** - Latest LTS version
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core 8** - ORM with InMemory database
- **MediatR** - CQRS pattern implementation
- **FluentValidation** - Request validation
- **Swagger/OpenAPI** - API documentation

## Features

- ✅ Full CRUD operations for surveys
- ✅ Create, Read, Update, Delete surveys
- ✅ Publish and Archive surveys
- ✅ Support for multiple question types
- ✅ Domain-driven design with rich domain models
- ✅ CQRS pattern with MediatR
- ✅ Request validation with FluentValidation
- ✅ RESTful API with proper HTTP verbs
- ✅ CORS enabled for Vue.js frontend
- ✅ Swagger UI for API testing

## API Endpoints

### Surveys

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/surveys` | Get all surveys |
| GET | `/api/surveys/{id}` | Get survey by ID |
| POST | `/api/surveys` | Create new survey |
| PUT | `/api/surveys/{id}` | Update survey |
| DELETE | `/api/surveys/{id}` | Delete survey |
| POST | `/api/surveys/{id}/publish` | Publish survey |
| POST | `/api/surveys/{id}/archive` | Archive survey |

## Getting Started

### Prerequisites

- .NET 8 SDK
- Visual Studio 2022, VS Code, or Rider

### Running the API

1. Navigate to the backend directory:
```powershell
cd backend/SurveyApi
```

2. Restore dependencies:
```powershell
dotnet restore
```

3. Run the API:
```powershell
dotnet run
```

The API will start at `http://localhost:3000`

4. Access Swagger UI:
Open browser to `http://localhost:3000/swagger`

### Building

```powershell
dotnet build
```

### Running Tests

```powershell
dotnet test
```

## Configuration

The application uses InMemory database by default for development. To use SQL Server:

1. Update `appsettings.json` with your connection string
2. In `Infrastructure/DependencyInjection.cs`, uncomment SQL Server configuration:

```csharp
services.AddDbContext<SurveyDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
```

3. Run migrations:
```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Domain Model

### Survey Entity
- **Id**: Unique identifier
- **Title**: Survey title (max 200 chars)
- **Description**: Survey description (max 1000 chars)
- **Questions**: Collection of questions
- **Status**: Draft, Published, or Archived
- **CreatedAt**: Creation timestamp
- **UpdatedAt**: Last update timestamp

### Question Entity
- **Id**: Unique identifier
- **Text**: Question text
- **Type**: text, multiple_choice, checkbox, rating, date
- **Options**: Array of options (for choice questions)
- **Required**: Boolean flag
- **Order**: Display order

## CORS Configuration

The API is configured to accept requests from:
- `http://localhost:5173` (Vite dev server)
- `http://localhost:3000`

Update `Program.cs` to add additional origins if needed.

## Project Structure

- **Domain Layer**: Pure C# with no dependencies, contains business logic
- **Application Layer**: Uses MediatR for CQRS, FluentValidation for validation
- **Infrastructure Layer**: EF Core for data access, repository implementations
- **API Layer**: Controllers, middleware, dependency injection configuration

## License

MIT
