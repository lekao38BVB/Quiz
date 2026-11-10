namespace QuizApp.Web.Models;

public sealed class QuizProgressState
{
    public int CurrentQuestionIndex { get; set; }

    public bool[] Answered { get; set; } = [];
}
