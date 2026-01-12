using SchoolWebsite.Models;

namespace SchoolWebsite.Services
{
    public interface IDataService
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(string id);
        Task<List<User>> GetUsersByRoleAsync(string role);
        Task<string> CreateUserAsync(User user);
        Task UpdateUserAsync(User user);
        
        Task<List<Course>> GetCoursesByTeacherIdAsync(string teacherId);
        Task<Course?> GetCourseByIdAsync(string id);
        Task<string> CreateCourseAsync(Course course);
        Task UpdateCourseAsync(Course course);
        
        Task<List<Quiz>> GetQuizzesByCourseIdAsync(string courseId);
        Task<Quiz?> GetQuizByIdAsync(string id);
        Task<string> CreateQuizAsync(Quiz quiz);
        Task UpdateQuizAsync(Quiz quiz);
        
        Task<List<QuizAttempt>> GetQuizAttemptsByStudentIdAsync(string studentId);
        Task<QuizAttempt?> GetQuizAttemptAsync(string quizId, string studentId);
        Task<string> CreateQuizAttemptAsync(QuizAttempt attempt);
        
        Task<List<Attendance>> GetAttendanceAsync(string courseId, DateTime date);
        Task<List<Attendance>> GetStudentAttendanceAsync(string studentId, string courseId);
        Task CreateAttendanceAsync(List<Attendance> attendances);
        Task DeleteAttendanceAsync(string courseId, DateTime date);
    }
}