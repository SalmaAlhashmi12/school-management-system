namespace SchoolWebsite.Models
{
    public class QuestionResult
    {
        public Question Question { get; set; } = new Question();
        public Answer? StudentAnswer { get; set; }
        public Answer? CorrectAnswer { get; set; }
        public bool IsCorrect { get; set; }
    }
}