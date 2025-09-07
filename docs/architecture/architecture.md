# LeetU Architecture Documentation

## Table of Contents
1. [Introduction](#introduction)
2. [Technology Stack](#technology-stack)
3. [Architectural Patterns](#architectural-patterns)
4. [Primary Components](#primary-components)
5. [System Architecture Diagrams](#system-architecture-diagrams)
6. [Data Flow and Component Interactions](#data-flow-and-component-interactions)
7. [Code Examples and Integrations](#code-examples-and-integrations)
8. [Extending the Project](#extending-the-project)
9. [Best Practices and Guidelines](#best-practices-and-guidelines)

## Introduction

### Project Purpose
LeetU is a comprehensive REST API implementation designed to demonstrate modern .NET development practices using Entity Framework Core and SQLite. The project serves as an educational archetype for building scalable, maintainable web APIs following clean architecture principles.

### Scope and Objectives
The API provides a complete student management system with the following core functionalities:
- Student CRUD operations with address information
- Course management and enrollment
- Many-to-many relationship handling between students and courses
- RESTful API endpoints with comprehensive documentation
- Unit testing across all layers
- Clean separation of concerns with layered architecture

The project emphasizes:
- **Testability**: Repository pattern enables easy mocking and testing
- **Maintainability**: Clear separation of concerns and dependency injection
- **Scalability**: Modular design allowing for future extensions
- **Documentation**: Swagger/OpenAPI integration for API exploration

## Technology Stack

| Category | Technology | Version | Purpose |
|----------|------------|---------|---------|
| **Framework** | ASP.NET Core | 6.0+ | Web API framework for building RESTful services |
| **ORM** | Entity Framework Core | 6.0+ | Object-relational mapping for database operations |
| **Database** | SQLite | - | Lightweight, file-based database for development and testing |
| **Language** | C# | 10.0+ | Primary programming language |
| **Testing** | xUnit | 2.4+ | Unit testing framework |
| **Documentation** | Swagger/OpenAPI | - | API documentation and testing interface |
| **Dependency Injection** | Microsoft.Extensions.DI | - | Built-in DI container for service registration |
| **Build Tool** | MSBuild | - | .NET project compilation and build system |

## Architectural Patterns

### Clean Architecture
LeetU follows Clean Architecture principles with four distinct layers:

1. **Presentation Layer** (Controllers)
   - Handles HTTP requests and responses
   - Minimal business logic
   - Delegates to application services

2. **Application Layer** (Services)
   - Contains business logic
   - Orchestrates data operations
   - Handles domain validation and exceptions

3. **Domain Layer** (Models)
   - Core business entities and interfaces
   - Domain-specific logic and rules
   - Independent of infrastructure concerns

4. **Infrastructure Layer** (Data)
   - Database context and repositories
   - External service integrations
   - Data persistence and retrieval

### Repository Pattern
The repository pattern abstracts data access operations:

- **Generic Repository**: `RepositoryCrud<T>` provides common CRUD operations
- **Specific Repositories**: Extend generic repository for entity-specific operations
- **Interface Segregation**: Each repository implements specific interfaces
- **Testability**: Easy to mock for unit testing

### Dependency Injection
- Constructor injection for all dependencies
- Service lifetime management (Scoped, Transient, Singleton)
- Interface-based programming for loose coupling

## Primary Components

| Component | Layer | Responsibility | Key Interfaces |
|-----------|-------|----------------|----------------|
| **StudentController** | Presentation | HTTP endpoints for student operations | `IStudentService` |
| **CourseController** | Presentation | HTTP endpoints for course operations | `ICourseService` |
| **StudentService** | Application | Student business logic and validation | `IStudentService` |
| **CourseService** | Application | Course business logic and validation | `ICourseService` |
| **StudentRepository** | Infrastructure | Student data access operations | `IStudentRepositoryCrud` |
| **CourseRepository** | Infrastructure | Course data access operations | `ICourseRepository` |
| **StudentContext** | Infrastructure | EF Core database context | `DbContext` |
| **EntityToModelMapper** | Application | Entity to model transformations | - |
| **ModelToEntityMapper** | Application | Model to entity transformations | - |

### Component Descriptions

#### Controllers
Thin layer handling HTTP requests, delegating to services for business logic.

#### Services
Contain business rules, validation, and orchestrate data operations through repositories.

#### Repositories
Abstract data access, providing CRUD operations and entity-specific queries.

#### Models
Data Transfer Objects (DTOs) for API communication, separate from database entities.

#### Entities
EF Core entities representing database tables with relationships and constraints.

#### Mappers
Handle transformation between entities and models to maintain separation of concerns.

## System Architecture Diagrams

### High-Level Architecture
```mermaid
graph TB
    A[Client Applications] --> B[ASP.NET Core Web API]
    B --> C[Controllers]
    C --> D[Services]
    D --> E[Repositories]
    E --> F[Entity Framework Core]
    F --> G[SQLite Database]

    H[Unit Tests] --> I[Services]
    H --> J[Repositories]
    H --> K[Mappers]
```

### Layered Architecture Flow
```mermaid
graph LR
    subgraph "Presentation Layer"
        CTRL[Controllers]
    end

    subgraph "Application Layer"
        SVC[Services]
        MAP[Mappers]
    end

    subgraph "Infrastructure Layer"
        REPO[Repositories]
        CTX[DbContext]
    end

    subgraph "Domain Layer"
        MOD[Models]
        ENT[Entities]
    end

    CTRL --> SVC
    SVC --> MAP
    SVC --> REPO
    REPO --> CTX
    MAP --> MOD
    MAP --> ENT
    CTX --> ENT
```

## Data Flow and Component Interactions

### Student Retrieval Sequence
```mermaid
sequenceDiagram
    participant Client
    participant Controller
    participant Service
    participant Repository
    participant Context
    participant Database

    Client->>Controller: GET /student/{id}
    Controller->>Service: GetStudents(id)
    Service->>Repository: Get(predicate, includes)
    Repository->>Context: Execute query
    Context->>Database: SQL Query
    Database-->>Context: Result set
    Context-->>Repository: Entities
    Repository-->>Service: Entities
    Service->>Service: Map to Models
    Service-->>Controller: Models
    Controller-->>Client: JSON Response
```

### Student-Course Enrollment Flow
```mermaid
flowchart TD
    A["POST /student/{id}/course/{cid}"] --> B{Validate Input}
    B --> C{Student Exists?}
    B --> D{Course Exists?}
    C --> E{Already Enrolled?}
    D --> E
    E --> F["Create StudentCourse Entity"]
    F --> G["Save Changes"]
    G --> H["Return Success"]
    C --> I["Throw NotFoundException"]
    D --> I
    E --> J["Throw CourseAlreadyAssignedException"]
```

## Code Examples and Integrations

### Dependency Injection Setup
```csharp
// Program.cs
builder.Services.AddSqlite<StudentContext>("DataSource=file:Student.db;Mode=ReadWrite");
builder.Services.AddScoped<IStudentRepositoryCrud, StudentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();
```

### Repository Pattern Implementation
```csharp
// Generic CRUD Repository
public class RepositoryCrud<T> : IRepositoryCrud<T> where T : class
{
    protected readonly StudentContext _context;
    protected readonly DbSet<T> _dbSet;

    public RepositoryCrud(StudentContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual IEnumerable<T> Get(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        string includeProperties = "")
    {
        IQueryable<T> query = _dbSet;

        if (filter != null)
            query = query.Where(filter);

        foreach (var includeProperty in includeProperties.Split
            (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            query = query.Include(includeProperty);
        }

        return orderBy != null ? orderBy(query).ToList() : query.ToList();
    }
}
```

### Service Layer Business Logic
```csharp
// StudentService.cs
public async Task<int> SetStudentCourseAsync(long studentId, long courseId)
{
    if (_studentCourseRepositoryCrud.HasCourse(studentId, courseId))
        throw new CourseAlreadyAssignedException(studentId, courseId);

    var courseEntity = await _courseRepository.GetAsync(courseId);
    if (courseEntity == null)
        throw new EntityNotFoundException($"The course with id {courseId} was not found");

    var studentEntity = _studentCourseRepositoryCrud.Get(s => s.StudentId == studentId).FirstOrDefault();
    if (studentEntity == null)
        throw new EntityNotFoundException($"The student with id {studentId} was not found");

    studentEntity.Course = courseEntity;
    _studentCourseRepositoryCrud.Update(studentEntity);

    var rowsAffected = await _courseRepository.SaveChangesAsync();
    return rowsAffected;
}
```

### Entity to Model Mapping
```csharp
// EntityToModel.cs
public static Student CreateStudentFromEntity<T>(Data.Entities.Student entity) where T : Student, new()
{
    return new T
    {
        Id = entity.Id,
        FirstName = entity.FirstName,
        LastName = entity.LastName,
        DateOfBirth = entity.DateOfBirth,
        Sex = (Models.Sex)entity.Sex,
        Address = entity.Address != null ? CreateAddressFromEntity(entity.Address) : null
    };
}
```

## Extending the Project

### Adding New Entities
1. Create entity class in `LeetU.Data.Entities`
2. Add DbSet to `StudentContext`
3. Configure relationships in `OnModelCreating`
4. Create repository interface and implementation
5. Add service interface and implementation
6. Create controller with endpoints
7. Add model classes and mappers
8. Update dependency injection in `Program.cs`

### Database Migrations
```bash
# Add migration
dotnet ef migrations add InitialCreate --project LeetU.Data

# Update database
dotnet ef database update --project LeetU
```

### Adding New Business Logic
1. Extend service methods with validation
2. Add custom exceptions in `Services.Exceptions`
3. Update repository for complex queries
4. Add unit tests for new functionality

## Best Practices and Guidelines

### Modularity
- Keep controllers thin and focused on HTTP concerns
- Services should contain only business logic
- Repositories handle data access abstraction
- Models remain simple data containers

### Scalability Considerations
- Use async/await for I/O operations
- Implement proper indexing on frequently queried fields
- Consider caching for read-heavy operations
- Use pagination for large result sets

### Security Best Practices
- Validate all input parameters
- Use parameterized queries (EF Core handles this)
- Implement proper error handling without exposing sensitive information
- Consider authentication/authorization for production use

### Testing Strategies
- Unit test services with mocked repositories
- Integration test controllers with in-memory database
- Test mappers for correct transformations
- Maintain high test coverage (>80%)

### Contribution Guidelines
1. Follow existing code style and naming conventions
2. Add unit tests for new functionality
3. Update documentation for API changes
4. Use meaningful commit messages
5. Create feature branches for new work
6. Ensure all tests pass before merging

### Performance Optimization
- Use `AsNoTracking()` for read-only queries
- Implement proper eager/lazy loading
- Batch database operations when possible
- Monitor query performance with EF Core logging

This architecture provides a solid foundation for building maintainable, testable, and scalable .NET APIs while demonstrating industry best practices and patterns.