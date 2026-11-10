using Domain.Models;

namespace Domain.Interfaces;

public interface IRepository
{
    IReadOnlyList<string> GetCategories();

    int GetTotalQuestions(string category);

    IReadOnlyList<Question> GetQuestions(string category, int[] questionPositions);

    void AddQuiz(Quiz quiz);

    IReadOnlyList<Quiz> GetHistory(string user);
}
