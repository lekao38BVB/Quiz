using Domain.Models;
using QuizApp.ApiService.Repositories;
using QuizApp.ApiService.Services;

namespace QuizApp.ApiService.Tests;

public sealed class QuizServiceTests
{
    [Fact]
    public void GetTemplates_ReturnsAllCategoriesWithFiveQuestions()
    {
        var repository = new InMemoryQuizRepository();
        var service = new QuizService(repository);

        var templates = service.GetTemplates();

        Assert.Equal(3, templates.Count);
        Assert.All(templates, template => Assert.Equal(5, template.Questions));
        Assert.All(repository.GetCategories(), category => Assert.Equal(10, repository.GetTotalQuestions(category)));
        Assert.Equal(
            ["agent design", "prompt engineering", "workflow automation"],
            templates.Select(template => template.Category).OrderBy(category => category));
    }

    [Fact]
    public void StartQuiz_ReturnsFiveUniqueQuestionsFromRequestedCategory()
    {
        var service = CreateService();

        var quiz = service.StartQuiz(new QuizTemplate
        {
            Category = "agent design",
            Questions = 5
        });

        Assert.Equal("agent design", quiz.Category);
        Assert.Equal(5, quiz.Questions.Length);
        Assert.Equal(5, quiz.Questions.Select(question => question.Position).Distinct().Count());
        Assert.All(quiz.Questions, question => Assert.Equal("agent design", question.Category));
    }

    [Fact]
    public void FinishQuiz_ScoresCanonicalAnswersInsteadOfSubmittedCorrectFlags()
    {
        var repository = new InMemoryQuizRepository();
        var service = new QuizService(repository);
        var startedQuiz = service.StartQuiz(new QuizTemplate
        {
            Category = "workflow automation",
            Questions = 5
        });
        var submittedQuiz = new Quiz
        {
            Category = startedQuiz.Category,
            Questions = startedQuiz.Questions.Select(CreateTamperedQuestion).ToArray(),
            Score = 99,
            Percentage = 99,
            User = "Ada",
            DateTime = default
        };

        var completedQuiz = service.FinishQuiz(submittedQuiz);

        Assert.Equal(0, completedQuiz.Score);
        Assert.Equal(0, completedQuiz.Percentage);
        Assert.NotEqual(default, completedQuiz.DateTime);

        var history = repository.GetHistory("Ada");
        var recordedQuiz = Assert.Single(history);
        Assert.Equal(0, recordedQuiz.Score);
    }

    [Fact]
    public void FinishQuiz_RejectsIncompleteQuiz()
    {
        var service = CreateService();
        var startedQuiz = service.StartQuiz(new QuizTemplate
        {
            Category = "prompt engineering",
            Questions = 5
        });
        var incompleteQuiz = new Quiz
        {
            Category = startedQuiz.Category,
            Questions = [startedQuiz.Questions[0]],
            User = "Ada"
        };

        var exception = Assert.Throws<ArgumentException>(() => service.FinishQuiz(incompleteQuiz));

        Assert.Contains("exactly 5 questions", exception.Message);
    }

    private static QuizService CreateService()
    {
        return new QuizService(new InMemoryQuizRepository());
    }

    private static Question CreateTamperedQuestion(Question question)
    {
        var incorrectAlternative = Array.FindIndex(question.Alternatives, alternative => !alternative.Correct);

        return new Question
        {
            Position = question.Position,
            Category = question.Category,
            Description = question.Description,
            Alternatives = question.Alternatives.Select((alternative, index) => new Alternative
            {
                Description = alternative.Description,
                Selected = index == incorrectAlternative,
                Correct = true,
                Explanation = alternative.Explanation
            }).ToArray()
        };
    }
}
