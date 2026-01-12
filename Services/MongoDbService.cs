using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SchoolWebsite.Models;

namespace SchoolWebsite.Services
{
    public class MongoDbService
    {
        private readonly IMongoDatabase _database;

        public MongoDbService(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);
        }

        public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
        public IMongoCollection<Course> Courses => _database.GetCollection<Course>("Courses");
        public IMongoCollection<StudentCourse> StudentCourses => _database.GetCollection<StudentCourse>("StudentCourses");
        public IMongoCollection<Quiz> Quizzes => _database.GetCollection<Quiz>("Quizzes");
        public IMongoCollection<QuizAttempt> QuizAttempts => _database.GetCollection<QuizAttempt>("QuizAttempts");
        public IMongoCollection<Attendance> Attendances => _database.GetCollection<Attendance>("Attendances");
    }
}