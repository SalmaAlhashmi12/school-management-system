# School Management Website

A web-based platform for educational institutions built with ASP.NET MVC and MongoDB.

## Features

### Teacher Features
- Register and manage account
- Create and manage courses
- Create and assign students to courses
- Mark attendance for students
- Create and publish quizzes with multiple choice questions
- View student progress and quiz results

### Student Features
- Login with credentials provided by teacher
- View enrolled courses
- Attempt published quizzes with timer
- View attendance records
- One-time quiz attempts with auto-submission

## Technology Stack

- **Framework**: ASP.NET MVC (.NET 8.0)
- **Database**: MongoDB
- **Authentication**: Session-based with BCrypt password hashing
- **Frontend**: Bootstrap 5, Razor Views
- **Security**: Anti-forgery tokens, server-side validation

## Prerequisites

- .NET 8.0 SDK
- MongoDB (local or cloud instance)
- Visual Studio or VS Code (optional)

## Setup Instructions

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd SchoolWebsite
   ```

2. **Install dependencies**
   ```bash
   dotnet restore
   ```

3. **Configure MongoDB**
   - Update `appsettings.json` with your MongoDB connection string:
   ```json
   {
     "MongoDbSettings": {
       "ConnectionString": "mongodb://localhost:27017",
       "DatabaseName": "SchoolManagement"
     }
   }
   ```

4. **Build the project**
   ```bash
   dotnet build
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the application**
   - Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000`
   - Register as a teacher to get started

## Usage

### Getting Started
1. Register as a teacher using the registration form
2. Login with your credentials
3. Create courses from the teacher dashboard
4. Add students and assign them to courses
5. Create quizzes for your courses
6. Mark attendance for students

### Student Access
- Students cannot self-register
- Teachers create student accounts and provide login credentials
- Students can login and access their assigned courses
- Students can attempt quizzes once with enforced timers

## Project Structure

```
SchoolWebsite/
├── Controllers/          # MVC Controllers
├── Models/              # Data models and view models
├── Views/               # Razor views
├── Services/            # MongoDB service
├── wwwroot/            # Static files (CSS, JS, images)
├── Program.cs          # Application entry point
└── appsettings.json    # Configuration
```

## Security Features

- Password hashing using BCrypt
- Session-based authentication
- Role-based authorization (Teacher/Student)
- Anti-forgery token protection
- Server-side input validation

## Database Collections

- **Users**: Teacher and Student accounts
- **Courses**: Course information and student assignments
- **Quizzes**: Quiz questions and answers
- **QuizAttempts**: Student quiz submissions and scores
- **Attendances**: Daily attendance records

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## License

This project is licensed under the MIT License.