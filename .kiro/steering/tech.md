# Technology Stack & Build System

## Framework & Architecture
- **Framework**: ASP.NET MVC (.NET)
- **Pattern**: Model-View-Controller (MVC)
- **Authentication**: ASP.NET Identity
- **Database**: Entity Framework (assumed)

## Key Technologies
- **Backend**: C# with ASP.NET MVC
- **Authentication**: ASP.NET Identity with role-based authorization
- **Security**: Password hashing, anti-forgery tokens, server-side validation
- **UI**: Razor views with responsive design

## Development Standards

### Security Requirements
- Use `[Authorize(Roles="Teacher")]` for teacher-only actions
- Use `[Authorize(Roles="Student")]` for student-only actions
- Always implement anti-forgery tokens for forms
- Server-side validation for all inputs
- Password hashing via ASP.NET Identity

### Code Conventions
- Follow standard ASP.NET MVC naming conventions
- Controllers end with "Controller" (e.g., `TeacherController`)
- Views organized by controller in Views folder
- Models represent database entities and business logic
- Use proper HTTP verbs (GET for display, POST for actions)

## Common Commands
```bash
# Build the project
dotnet build

# Run the application
dotnet run

# Restore packages
dotnet restore

# Create database migration
dotnet ef migrations add [MigrationName]

# Update database
dotnet ef database update
```

## Database Patterns
- Use Entity Framework Code First approach
- Foreign key relationships for data integrity
- Proper indexing on frequently queried fields (UserId, CourseId)
- Soft deletes where appropriate for audit trails