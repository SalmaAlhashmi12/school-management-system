using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using SchoolWebsite.Models;
using SchoolWebsite.Services;
using BCrypt.Net;
using OfficeOpenXml;

namespace SchoolWebsite.Controllers
{
    [TeacherAuthorize]
    public class TeacherController : BaseController
    {
        private readonly MongoDbService _mongoDbService;

        public TeacherController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var courses = await _mongoDbService.Courses
                .Find(c => c.TeacherId == CurrentUserId)
                .ToListAsync();

            var totalStudents = 0;
            foreach (var course in courses)
            {
                totalStudents += course.StudentIds.Count;
            }

            var courseIds = courses.Select(c => c.Id).ToList();
            var allQuizzes = await _mongoDbService.Quizzes
                .Find(q => courseIds.Contains(q.CourseId))
                .ToListAsync();

            var upcomingQuizzes = allQuizzes.Where(q => q.IsPublished).ToList();

            ViewBag.TotalCourses = courses.Count;
            ViewBag.TotalStudents = totalStudents;
            ViewBag.UpcomingQuizzes = upcomingQuizzes.Count;
            ViewBag.AllQuizzes = allQuizzes;

            return View(courses);
        }

        [HttpGet]
        public async Task<IActionResult> Students()
        {
            var courses = await _mongoDbService.Courses
                .Find(c => c.TeacherId == CurrentUserId)
                .ToListAsync();

            var allStudentIds = courses.SelectMany(c => c.StudentIds).Distinct().ToList();
            var students = await _mongoDbService.Users
                .Find(u => allStudentIds.Contains(u.Id!) && u.Role == "Student")
                .ToListAsync();

            ViewBag.Courses = courses;
            return View(students);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStudent(string name, string email, string password, string courseId)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "Name, email, and password are required";
                return RedirectToAction("Students");
            }

            if (password.Length < 6)
            {
                TempData["Error"] = "Password must be at least 6 characters long";
                return RedirectToAction("Students");
            }

            var existingUser = await _mongoDbService.Users
                .Find(u => u.Email == email)
                .FirstOrDefaultAsync();

            if (existingUser != null)
            {
                TempData["Error"] = "Email already exists";
                return RedirectToAction("Students");
            }

            var student = new User
            {
                Name = name,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = "Student"
            };

            await _mongoDbService.Users.InsertOneAsync(student);

            if (!string.IsNullOrEmpty(courseId))
            {
                var course = await _mongoDbService.Courses.Find(c => c.Id == courseId).FirstOrDefaultAsync();
                if (course != null && course.TeacherId == CurrentUserId)
                {
                    course.StudentIds.Add(student.Id!);
                    await _mongoDbService.Courses.ReplaceOneAsync(c => c.Id == courseId, course);
                }
            }

            TempData["Success"] = $"Student '{name}' created successfully with email: {email}";
            return RedirectToAction("Students");
        }

        [HttpGet]
        public async Task<IActionResult> Attendance(string courseId)
        {
            var course = await _mongoDbService.Courses
                .Find(c => c.Id == courseId && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            var students = await _mongoDbService.Users
                .Find(u => course.StudentIds.Contains(u.Id!) && u.Role == "Student")
                .ToListAsync();

            var today = DateTime.Today;
            var todayAttendance = await _mongoDbService.Attendances
                .Find(a => a.CourseId == courseId && a.Date.Date == today)
                .ToListAsync();

            ViewBag.Course = course;
            ViewBag.TodayAttendance = todayAttendance;
            ViewBag.Today = today;

            return View(students);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAttendance(string courseId, Dictionary<string, string> attendance)
        {
            var course = await _mongoDbService.Courses
                .Find(c => c.Id == courseId && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            var today = DateTime.Today;

            // Remove existing attendance for today
            await _mongoDbService.Attendances
                .DeleteManyAsync(a => a.CourseId == courseId && a.Date.Date == today);

            // Add new attendance records
            var attendanceRecords = new List<Attendance>();
            foreach (var item in attendance)
            {
                attendanceRecords.Add(new Attendance
                {
                    StudentId = item.Key,
                    CourseId = courseId,
                    Date = today,
                    Status = item.Value
                });
            }

            if (attendanceRecords.Any())
                await _mongoDbService.Attendances.InsertManyAsync(attendanceRecords);

            TempData["Success"] = "Attendance marked successfully";
            return RedirectToAction("Attendance", new { courseId });
        }

        [HttpGet]
        public async Task<IActionResult> ViewAttendance(string courseId)
        {
            var course = await _mongoDbService.Courses
                .Find(c => c.Id == courseId && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            var students = await _mongoDbService.Users
                .Find(u => course.StudentIds.Contains(u.Id!) && u.Role == "Student")
                .ToListAsync();

            var attendanceRecords = await _mongoDbService.Attendances
                .Find(a => a.CourseId == courseId)
                .SortByDescending(a => a.Date)
                .ToListAsync();

            // Group attendance by date
            var attendanceByDate = attendanceRecords
                .GroupBy(a => a.Date.Date)
                .OrderByDescending(g => g.Key)
                .ToDictionary(g => g.Key, g => g.ToList());

            ViewBag.Course = course;
            ViewBag.Students = students;
            ViewBag.AttendanceByDate = attendanceByDate;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ExportAttendance(string courseId)
        {
            var course = await _mongoDbService.Courses
                .Find(c => c.Id == courseId && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            var students = await _mongoDbService.Users
                .Find(u => course.StudentIds.Contains(u.Id!) && u.Role == "Student")
                .ToListAsync();

            var attendanceRecords = await _mongoDbService.Attendances
                .Find(a => a.CourseId == courseId)
                .SortBy(a => a.Date)
                .ToListAsync();

            // Set EPPlus license context
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Attendance Report");

            // Headers
            worksheet.Cells[1, 1].Value = "Course";
            worksheet.Cells[1, 2].Value = course.CourseName;
            worksheet.Cells[2, 1].Value = "Generated";
            worksheet.Cells[2, 2].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            // Column headers
            int row = 4;
            worksheet.Cells[row, 1].Value = "Student Name";
            worksheet.Cells[row, 2].Value = "Email";

            // Get unique dates
            var dates = attendanceRecords.Select(a => a.Date.Date).Distinct().OrderBy(d => d).ToList();
            int col = 3;
            foreach (var date in dates)
            {
                worksheet.Cells[row, col].Value = date.ToString("MMM dd");
                col++;
            }

            // Student data
            row = 5;
            foreach (var student in students)
            {
                worksheet.Cells[row, 1].Value = student.Name;
                worksheet.Cells[row, 2].Value = student.Email;

                col = 3;
                foreach (var date in dates)
                {
                    var attendance = attendanceRecords.FirstOrDefault(a => a.StudentId == student.Id && a.Date.Date == date);
                    worksheet.Cells[row, col].Value = attendance?.Status ?? "N/A";
                    col++;
                }
                row++;
            }

            // Style the headers
            using (var range = worksheet.Cells[4, 1, 4, col - 1])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }

            // Auto-fit columns
            worksheet.Cells.AutoFitColumns();

            var fileName = $"Attendance_{course.CourseName}_{DateTime.Now:yyyyMMdd}.xlsx";
            var fileBytes = package.GetAsByteArray();

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        private string GenerateRandomPassword()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}