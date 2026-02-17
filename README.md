# Todo CQRS Application

A modern ASP.NET Core REST API implementing the CQRS (Command Query Responsibility Segregation) pattern for Todo management.

## Project Architecture

This project follows a clean architecture with clear separation of concerns across multiple layers:

### 📁 Project Structure

```
├── API/                          # Presentation Layer
│   ├── Controllers/              # API endpoints
│   ├── Requests/                 # Request DTOs
│   ├── Exceptions/               # Global exception handling
│   └── Program.cs                # Application startup
│
├── Application/                  # Application Layer (CQRS)
│   ├── Todos/
│   │   ├── Commands/             # Write operations (CreateTodo, UpdateTodo, DeleteTodo)
│   │   ├── Queries/              # Read operations (GetTodo, GetTodoById)
│   │   └── Handlers/             # Command and Query handlers
│   ├── Behaviors/                # MediatR pipeline behaviors (validation, logging)
│   └── Common/                   # Shared exceptions and interfaces
│
├── Domain/                       # Domain Layer
│   └── Todos/                    # Domain entities
│       └── Todo.cs               # Todo entity model
│
└── Infrastructure/               # Data Access Layer
    └── Data/
        ├── AppDbContext.cs       # Entity Framework DbContext
        ├── Configurations/       # Entity configurations
        └── Migrations/           # Database migrations
```

## 🏗️ Architecture Patterns

### CQRS (Command Query Responsibility Segregation)

- **Commands**: Modify state (Create, Update, Delete)
- **Queries**: Read state (Get, GetById)
- Implemented using MediatR for clean command/query dispatch

### Clean Architecture Principles

- **Separation of Concerns**: Each layer has a specific responsibility
- **Dependency Inversion**: High-level modules depend on abstractions
- **Testability**: Decoupled layers enable unit testing

## 🚀 Getting Started

### Prerequisites

- .NET 10.0 or later
- SQL Server or other supported database
- Visual Studio 2022 or VS Code

### Setup

1. **Clone the repository**

   ```bash
   git clone git@github.com:ramez00/CRUD-Using-CQRS.git
   cd "CRUD Using CQRS"
   ```

2. **Restore dependencies**

   ```bash
   dotnet restore
   ```

3. **Update database connection**
   - Modify connection string in `appsettings.json`

4. **Run migrations**

   ```bash
   dotnet ef database update --project infrastructure
   ```

5. **Build and run**
   ```bash
   dotnet run --project API
   ```

The API will be available at `https://localhost:5000`

## 📡 API Endpoints

### Get All Todos

```
GET /api/todo
```

### Get Todo by ID

```
GET /api/todo/{id}
```

### Create Todo

```
POST /api/todo
Content-Type: application/json

{
  "title": "My Todo Item"
}
```

### Update Todo

```
PUT /api/todo/{id}
Content-Type: application/json

{
  "title": "Updated Title",
  "completed": true
}
```

### Delete Todo

```
DELETE /api/todo/{id}
```

## 🛠️ Technologies Used

- **ASP.NET Core 10.0** - Web framework
- **Entity Framework Core** - ORM
- **MediatR** - Mediator pattern implementation
- **FluentValidation** - Validation pipeline
- **SQL Server** - Database

## 📝 Key Components

### Commands

- `CreateTodoCommand` - Creates a new todo
- `UpdateTodoCommand` - Updates an existing todo
- `DeleteTodoCommand` - Deletes a todo

### Queries

- `GetTodoQuery` - Retrieves all todos
- `GetTodoByIdQuery` - Retrieves a specific todo

### Validation

- Centralized validation through `ValidationBehavior`
- Automatic validation on command/query execution

### Exception Handling

- Global exception handler in `GlobalExceptionHandler`
- Custom exceptions (e.g., `NotFoundException`)

## 🔧 Development

### Adding a New Feature

1. Create a command or query in `Application/Todos/{Commands|Queries}/`
2. Implement the handler
3. Create a request DTO in `API/Requests/`
4. Add the endpoint in `TodoController`

### Running Tests

```bash
dotnet test
```

## 📚 Resources

- [CQRS Pattern Documentation](https://martinfowler.com/bliki/CQRS.html)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [MediatR Documentation](https://github.com/jbogard/MediatR)

## 📄 License

This project is open source and available under the MIT License.
