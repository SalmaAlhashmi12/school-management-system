# Project Structure & Organization

## ASP.NET MVC Project Layout

```
SchoolManagement/
├── Controllers/
│   ├── AccountController.cs      # Login, Register, Logout
│   ├── TeacherController.cs      # Teacher dashboard, student management
│   ├── StudentController.cs      # Student dashboard, course access
│   ├── CourseController.cs       # Course creation and management
│   ├── QuizController.cs         # Quiz creation and attempts
│   └── ProfileController.cs      # Profile view/edit
├── Models/
│   ├── User.cs                   # User entity (Teacher/Student)
│   ├── Course.cs                 # Course entity
│   ├── StudentCourse.cs          # Many-to-many relationship
│   ├── Attendance.cs             # Attendance tracking
│   ├── Quiz.cs                   # Quiz entity
│   ├── Question.cs               # Quiz questions
│   └── Answer.cs                 # Question answers
├── Views/
│   ├── Account/
│   │   ├── Login.cshtml
│   │   └── Register.cshtml
│   ├── Teacher/
│   │   ├── Dashboard.cshtml
│   │   ├── Students.cshtml
│   │   ├── Attendance.cshtml
│   │   └── CreateQuiz.cshtml
│   ├── Student/
│   │   ├── Dashboard.cshtml
│   │   └── CourseDetails.cshtml
│   ├── Profile/
│   │   └── Edit.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       └── _ViewStart.cshtml
├── Data/
│   └── ApplicationDbContext.cs   # Entity Framework context
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── images/
└── appsettings.json
```

## Naming Conventions

### Controllers
- End with "Controller" suffix
- Use PascalCase (e.g., `TeacherController`)
- Group related actions logically
- Separate concerns (authentication vs. business logic)

### Models
- Represent database entities
- Use singular names (e.g., `User`, not `Users`)
- Include navigation properties for relationships
- Follow Entity Framework conventions

### Views
- Organized by controller name in Views folder
- Use descriptive action names (e.g., `Dashboard.cshtml`)
- Shared components in Views/Shared
- Consistent layout inheritance

## Data Relationships

### Core Entities
- **User** (base for Teacher/Student roles)
- **Course** (belongs to Teacher)
- **StudentCourse** (many-to-many junction)
- **Quiz** (belongs to Course)
- **Attendance** (tracks Student presence in Course)

### Key Relationships
- Teacher → Courses (one-to-many)
- Course → Students (many-to-many via StudentCourse)
- Course → Quizzes (one-to-many)
- Quiz → Questions → Answers (hierarchical)

## File Organization Rules
- Keep controllers focused on single responsibilities
- Models should contain business logic and validation
- Views should be minimal with logic in controllers/models
- Use partial views for reusable UI components
- Separate data access logic in repository pattern if needed