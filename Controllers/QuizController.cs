using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Bson;
using SchoolWebsite.Models;
using SchoolWebsite.Services;

namespace SchoolWebsite.Controllers
{
    public class QuizController : BaseController
    {
        private readonly MongoDbService _mongoDbService;

        public QuizController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        [TeacherAuthorize]
        [HttpGet]
        public async Task<IActionResult> Create(string courseId)
        {
            var course = await _mongoDbService.Courses
                .Find(c => c.Id == courseId && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            ViewBag.Course = course;
            return View();
        }

        [TeacherAuthorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string courseId, string title, int duration, List<string> questionTexts, List<List<string>> answerTexts, List<int> correctAnswers)
        {
            var course = await _mongoDbService.Courses
                .Find(c => c.Id == courseId && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            if (string.IsNullOrEmpty(title) || duration <= 0 || questionTexts == null || !questionTexts.Any())
            {
                TempData["Error"] = "Please fill all required fields";
                ViewBag.Course = course;
                return View();
            }

            var quiz = new Quiz
            {
                CourseId = courseId,
                Title = title,
                Duration = duration,
                Questions = new List<Question>()
            };

            for (int i = 0; i < questionTexts.Count; i++)
            {
                if (string.IsNullOrEmpty(questionTexts[i]) || answerTexts[i] == null || answerTexts[i].Count < 2)
                    continue;

                var question = new Question
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Text = questionTexts[i],
                    Answers = new List<Answer>()
                };

                for (int j = 0; j < answerTexts[i].Count; j++)
                {
                    if (!string.IsNullOrEmpty(answerTexts[i][j]))
                    {
                        question.Answers.Add(new Answer
                        {
                            Id = ObjectId.GenerateNewId().ToString(),
                            Text = answerTexts[i][j],
                            IsCorrect = correctAnswers[i] == j
                        });
                    }
                }

                if (question.Answers.Any())
                    quiz.Questions.Add(question);
            }

            await _mongoDbService.Quizzes.InsertOneAsync(quiz);

            TempData["Success"] = "Quiz created successfully";
            return RedirectToAction("Dashboard", "Teacher");
        }

        [TeacherAuthorize]
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var quiz = await _mongoDbService.Quizzes.Find(q => q.Id == id).FirstOrDefaultAsync();
            if (quiz == null)
                return NotFound();

            var course = await _mongoDbService.Courses
                .Find(c => c.Id == quiz.CourseId && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            ViewBag.Course = course;
            return View(quiz);
        }

        [TeacherAuthorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string title, int duration, List<string> questionTexts, List<List<string>> answerTexts, List<int> correctAnswers)
        {
            var quiz = await _mongoDbService.Quizzes.Find(q => q.Id == id).FirstOrDefaultAsync();
            if (quiz == null)
                return NotFound();

            var course = await _mongoDbService.Courses
                .Find(c => c.Id == quiz.CourseId && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            if (string.IsNullOrEmpty(title) || duration <= 0 || questionTexts == null || !questionTexts.Any())
            {
                TempData["Error"] = "Please fill all required fields";
                ViewBag.Course = course;
                return View(quiz);
            }

            // Check if quiz has been attempted by students
            var hasAttempts = await _mongoDbService.QuizAttempts
                .Find(qa => qa.QuizId == id)
                .AnyAsync();

            if (hasAttempts)
            {
                TempData["Error"] = "Cannot edit quiz that has already been attempted by students";
                return RedirectToAction("Dashboard", "Teacher");
            }

            quiz.Title = title;
            quiz.Duration = duration;
            quiz.Questions = new List<Question>();

            for (int i = 0; i < questionTexts.Count; i++)
            {
                if (string.IsNullOrEmpty(questionTexts[i]) || answerTexts[i] == null || answerTexts[i].Count < 2)
                    continue;

                var question = new Question
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Text = questionTexts[i],
                    Answers = new List<Answer>()
                };

                for (int j = 0; j < answerTexts[i].Count; j++)
                {
                    if (!string.IsNullOrEmpty(answerTexts[i][j]))
                    {
                        question.Answers.Add(new Answer
                        {
                            Id = ObjectId.GenerateNewId().ToString(),
                            Text = answerTexts[i][j],
                            IsCorrect = correctAnswers[i] == j
                        });
                    }
                }

                if (question.Answers.Any())
                    quiz.Questions.Add(question);
            }

            await _mongoDbService.Quizzes.ReplaceOneAsync(q => q.Id == id, quiz);

            TempData["Success"] = "Quiz updated successfully";
            return RedirectToAction("Dashboard", "Teacher");
        }

        [TeacherAuthorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Publish(string id)
        {
            var quiz = await _mongoDbService.Quizzes.Find(q => q.Id == id).FirstOrDefaultAsync();
            if (quiz == null)
                return NotFound();

            var course = await _mongoDbService.Courses
                .Find(c => c.Id == quiz.CourseId && c.TeacherId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            quiz.IsPublished = true;
            await _mongoDbService.Quizzes.ReplaceOneAsync(q => q.Id == id, quiz);

            TempData["Success"] = "Quiz published successfully";
            return RedirectToAction("Dashboard", "Teacher");
        }

        [StudentAuthorize]
        [HttpGet]
        public async Task<IActionResult> Attempt(string id)
        {
            var quiz = await _mongoDbService.Quizzes
                .Find(q => q.Id == id && q.IsPublished)
                .FirstOrDefaultAsync();

            if (quiz == null)
                return NotFound();

            var course = await _mongoDbService.Courses
                .Find(c => c.Id == quiz.CourseId && c.StudentIds.Contains(CurrentUserId!))
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            var existingAttempt = await _mongoDbService.QuizAttempts
                .Find(qa => qa.QuizId == id && qa.StudentId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (existingAttempt != null)
            {
                TempData["Error"] = "You have already attempted this quiz";
                return RedirectToAction("CourseDetails", "Student", new { id = quiz.CourseId });
            }

            return View(quiz);
        }

        [StudentAuthorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(string quizId, Dictionary<string, string>? answers)
        {
            var quiz = await _mongoDbService.Quizzes
                .Find(q => q.Id == quizId && q.IsPublished)
                .FirstOrDefaultAsync();

            if (quiz == null)
                return NotFound();

            var existingAttempt = await _mongoDbService.QuizAttempts
                .Find(qa => qa.QuizId == quizId && qa.StudentId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (existingAttempt != null)
            {
                TempData["Error"] = "You have already attempted this quiz";
                return RedirectToAction("CourseDetails", "Student", new { id = quiz.CourseId });
            }

            // Initialize answers dictionary if null
            answers ??= new Dictionary<string, string>();

            int score = 0;
            int totalQuestions = quiz.Questions.Count;

            foreach (var question in quiz.Questions)
            {
                // Check if question ID is not null and exists in answers
                if (!string.IsNullOrEmpty(question.Id) && answers.ContainsKey(question.Id))
                {
                    var selectedAnswerId = answers[question.Id];
                    if (!string.IsNullOrEmpty(selectedAnswerId))
                    {
                        var selectedAnswer = question.Answers.FirstOrDefault(a => a.Id == selectedAnswerId);
                        if (selectedAnswer != null && selectedAnswer.IsCorrect)
                            score++;
                    }
                }
            }

            var attempt = new QuizAttempt
            {
                QuizId = quizId,
                StudentId = CurrentUserId!,
                Answers = answers,
                Score = score,
                CompletedAt = DateTime.UtcNow,
                IsCompleted = true
            };

            await _mongoDbService.QuizAttempts.InsertOneAsync(attempt);

            // Redirect to results page instead of course details
            return RedirectToAction("Results", new { attemptId = attempt.Id });
        }

        [StudentAuthorize]
        [HttpGet]
        public async Task<IActionResult> Results(string attemptId)
        {
            var attempt = await _mongoDbService.QuizAttempts
                .Find(qa => qa.Id == attemptId && qa.StudentId == CurrentUserId)
                .FirstOrDefaultAsync();

            if (attempt == null)
                return NotFound();

            var quiz = await _mongoDbService.Quizzes
                .Find(q => q.Id == attempt.QuizId)
                .FirstOrDefaultAsync();

            if (quiz == null)
                return NotFound();

            var course = await _mongoDbService.Courses
                .Find(c => c.Id == quiz.CourseId)
                .FirstOrDefaultAsync();

            if (course == null)
                return NotFound();

            // Calculate detailed results
            var detailedResults = new List<QuestionResult>();
            foreach (var question in quiz.Questions)
            {
                string? studentAnswerId = null;
                if (!string.IsNullOrEmpty(question.Id) && attempt.Answers != null && attempt.Answers.ContainsKey(question.Id))
                {
                    studentAnswerId = attempt.Answers[question.Id];
                }
                
                var studentAnswer = question.Answers.FirstOrDefault(a => a.Id == studentAnswerId);
                var correctAnswer = question.Answers.FirstOrDefault(a => a.IsCorrect);

                detailedResults.Add(new QuestionResult
                {
                    Question = question,
                    StudentAnswer = studentAnswer,
                    CorrectAnswer = correctAnswer,
                    IsCorrect = studentAnswer != null && studentAnswer.IsCorrect
                });
            }

            ViewBag.Quiz = quiz;
            ViewBag.Course = course;
            ViewBag.Attempt = attempt;
            ViewBag.DetailedResults = detailedResults;
            ViewBag.Percentage = quiz.Questions.Count > 0 ? (attempt.Score * 100.0 / quiz.Questions.Count) : 0;

            return View();
        }
    }
}