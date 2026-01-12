using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using SchoolWebsite.Models;
using SchoolWebsite.Services;

namespace SchoolWebsite.Controllers
{
    [StudentAuthorize]
    public class StudentController : BaseController
    {
        private readonly MongoDbService _mongoDbService;

        public StudentController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var courses = await _mongoDbService.Courses
                .Find(c => c.StudentIds.Contains(CurrentUserId!))
                .ToListAsync();

            var courseIds = courses.Select(c => c.Id).ToList();
            var availableQuizzes = await _mongoDbService.Quizzes
                .Find(q => courseIds.Contains(q.CourseId) && q.IsPublished)
                .ToListAsync();

            var attemptedQuizIds = await _mongoDbService.QuizAttempts
                .Find(qa => qa.StudentId == CurrentUserId)
                .Project(qa => qa.QuizId)
                .ToListAsync();

            var pendingQuizzes = availableQuizzes.Where(q => !attemptedQuizIds.Contains(q.Id!)).ToList();

            ViewBag.PendingQuizzes = pendingQuizzes.Count;
            ViewBag.CompletedQuizzes = attemptedQuizIds.Count;

            return View(courses);
        }

        public async Task<IActionResult> CourseDetails(string id)
        {
            var course = await _mongoDbService.Courses
                .Find(c => c.Id == id && c.StudentIds.Contains(CurrentUserId!))
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            var quizzes = await _mongoDbService.Quizzes
                .Find(q => q.CourseId == id && q.IsPublished)
                .ToListAsync();

            var attemptedQuizIds = await _mongoDbService.QuizAttempts
                .Find(qa => qa.StudentId == CurrentUserId)
                .Project(qa => qa.QuizId)
                .ToListAsync();

            var quizAttempts = await _mongoDbService.QuizAttempts
                .Find(qa => qa.StudentId == CurrentUserId && quizzes.Select(q => q.Id).Contains(qa.QuizId))
                .ToListAsync();

            var attendance = await _mongoDbService.Attendances
                .Find(a => a.StudentId == CurrentUserId && a.CourseId == id)
                .SortByDescending(a => a.Date)
                .ToListAsync();

            ViewBag.Quizzes = quizzes;
            ViewBag.AttemptedQuizIds = attemptedQuizIds;
            ViewBag.QuizAttempts = quizAttempts;
            ViewBag.Attendance = attendance;

            return View(course);
        }
    }
}