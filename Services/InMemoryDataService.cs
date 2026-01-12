using SchoolWebsite.Models;

namespace SchoolWebsite.Services
{
    public class InMemoryDataService
    {
        private readonly List<User> _users = new();
        private readonly List<Course> _courses = new();
        private readonly List<Quiz> _quizzes = new();
        private readonly List<QuizAttempt> _quizAttempts = new();
        private readonly List<Attendance> _attendances = new();

        // Simulate MongoDB collections
        public InMemoryCollection<User> Users { get; }
        public InMemoryCollection<Course> Courses { get; }
        public InMemoryCollection<Quiz> Quizzes { get; }
        public InMemoryCollection<QuizAttempt> QuizAttempts { get; }
        public InMemoryCollection<Attendance> Attendances { get; }

        public InMemoryDataService()
        {
            Users = new InMemoryCollection<User>(_users);
            Courses = new InMemoryCollection<Course>(_courses);
            Quizzes = new InMemoryCollection<Quiz>(_quizzes);
            QuizAttempts = new InMemoryCollection<QuizAttempt>(_quizAttempts);
            Attendances = new InMemoryCollection<Attendance>(_attendances);

            SeedData();
        }

        private void SeedData()
        {
            // Add a sample teacher
            var teacher = new User
            {
                Id = "teacher1",
                Name = "John Teacher",
                Email = "teacher@school.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                Role = "Teacher"
            };
            _users.Add(teacher);

            // Add a sample student
            var student = new User
            {
                Id = "student1",
                Name = "Jane Student",
                Email = "student@school.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("student123"),
                Role = "Student"
            };
            _users.Add(student);

            // Add a sample course
            var course = new Course
            {
                Id = "course1",
                CourseName = "Mathematics 101",
                Description = "Basic Mathematics Course",
                TeacherId = teacher.Id,
                StudentIds = new List<string> { student.Id }
            };
            _courses.Add(course);
        }
    }

    // Simple in-memory collection that mimics MongoDB collection interface
    public class InMemoryCollection<T> where T : class
    {
        private readonly List<T> _items;

        public InMemoryCollection(List<T> items)
        {
            _items = items;
        }

        public Task<T?> Find(Func<T, bool> predicate)
        {
            var result = _items.FirstOrDefault(predicate);
            return Task.FromResult(result);
        }

        public Task<List<T>> FindAll(Func<T, bool> predicate)
        {
            var results = _items.Where(predicate).ToList();
            return Task.FromResult(results);
        }

        public Task<List<T>> ToListAsync()
        {
            return Task.FromResult(_items.ToList());
        }

        public Task InsertOneAsync(T item)
        {
            // Generate ID if needed
            if (item is User user && string.IsNullOrEmpty(user.Id))
                user.Id = Guid.NewGuid().ToString();
            else if (item is Course course && string.IsNullOrEmpty(course.Id))
                course.Id = Guid.NewGuid().ToString();
            else if (item is Quiz quiz && string.IsNullOrEmpty(quiz.Id))
                quiz.Id = Guid.NewGuid().ToString();
            else if (item is QuizAttempt attempt && string.IsNullOrEmpty(attempt.Id))
                attempt.Id = Guid.NewGuid().ToString();
            else if (item is Attendance attendance && string.IsNullOrEmpty(attendance.Id))
                attendance.Id = Guid.NewGuid().ToString();

            _items.Add(item);
            return Task.CompletedTask;
        }

        public Task InsertManyAsync(IEnumerable<T> items)
        {
            foreach (var item in items)
            {
                InsertOneAsync(item);
            }
            return Task.CompletedTask;
        }

        public Task ReplaceOneAsync(Func<T, bool> predicate, T replacement)
        {
            var index = _items.FindIndex(x => predicate(x));
            if (index >= 0)
            {
                _items[index] = replacement;
            }
            return Task.CompletedTask;
        }

        public Task DeleteManyAsync(Func<T, bool> predicate)
        {
            _items.RemoveAll(x => predicate(x));
            return Task.CompletedTask;
        }
    }
}