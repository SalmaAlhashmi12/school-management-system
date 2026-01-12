using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using SchoolWebsite.Models;
using SchoolWebsite.Services;

namespace SchoolWebsite.Controllers
{
    [TeacherAuthorize]
    public class CourseController : BaseController
    {
        private readonly MongoDbService _mongoDbService;

        public CourseController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string courseName, string description)
        {
            if (string.IsNullOrEmpty(courseName))
            {
                ModelState.AddModelError("courseName", "Course name is required");
                return View();
            }

            var course = new Course
            {
                CourseName = courseName,
                Description = description ?? string.Empty,
                TeacherId = CurrentUserId!
            };

            await _mongoDbService.Courses.InsertOneAsync(course);

            TempData["Success"] = "Course created successfully";
            return RedirectToAction("Dashboard", "Teacher");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var course = await _mongoDbService.Courses
                .Find(c => c.Id == id && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string courseName, string description)
        {
            var course = await _mongoDbService.Courses
                .Find(c => c.Id == id && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            if (string.IsNullOrEmpty(courseName))
            {
                ModelState.AddModelError("courseName", "Course name is required");
                return View(course);
            }

            course.CourseName = courseName;
            course.Description = description ?? string.Empty;

            await _mongoDbService.Courses.ReplaceOneAsync(c => c.Id == id, course);

            TempData["Success"] = "Course updated successfully";
            return RedirectToAction("Dashboard", "Teacher");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignStudent(string courseId, string studentId)
        {
            var course = await _mongoDbService.Courses
                .Find(c => c.Id == courseId && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            var student = await _mongoDbService.Users
                .Find(u => u.Id == studentId && u.Role == "Student")
                .FirstOrDefaultAsync();

            if (student == null)
                return NotFound();

            if (!course.StudentIds.Contains(studentId))
            {
                course.StudentIds.Add(studentId);
                await _mongoDbService.Courses.ReplaceOneAsync(c => c.Id == courseId, course);
            }

            TempData["Success"] = "Student assigned to course successfully";
            return RedirectToAction("Students", "Teacher");
        }
    }
}