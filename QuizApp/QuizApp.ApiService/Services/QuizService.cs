using Domain.Interfaces;
using Domain.Models;

namespace QuizApp.ApiService.Services;

public sealed class QuizService(IRepository repository)
{
    private const int DefaultQuestionCount = 5;

    public IReadOnlyList<QuizTemplate> GetTemplates()
    {
        return repository.GetCategories()
            .Select(category => new QuizTemplate
            {
                Category = category,
                Questions = DefaultQuestionCount
            })
            .ToArray();
    }

    public Quiz StartQuiz(QuizTemplate quizTemplate)
    {
        ArgumentNullException.ThrowIfNull(quizTemplate);
        ArgumentException.ThrowIfNullOrWhiteSpace(quizTemplate.Category);

        var totalQuestions = repository.GetTotalQuestions(quizTemplate.Category);
        if (totalQuestions < DefaultQuestionCount)
        {
            throw new ArgumentException("The quiz category is not available.", nameof(quizTemplate));
        }

        var positions = Enumerable.Range(0, totalQuestions).ToArray();
        Random.Shared.Shuffle(positions);

        return new Quiz
        {
            Category = quizTemplate.Category,
            Questions = repository.GetQuestions(quizTemplate.Category, positions[..DefaultQuestionCount]).ToArray(),
            Score = 0,
            Percentage = 0,
            User = string.Empty,
            DateTime = default
        };
    }

    public Quiz FinishQuiz(Quiz submittedQuiz)
    {
        ArgumentNullException.ThrowIfNull(submittedQuiz);
        ArgumentException.ThrowIfNullOrWhiteSpace(submittedQuiz.Category);
        ArgumentException.ThrowIfNullOrWhiteSpace(submittedQuiz.User);

        if (submittedQuiz.Questions is null || submittedQuiz.Questions.Length != DefaultQuestionCount)
        {
            throw new ArgumentException($"A completed quiz must include exactly {DefaultQuestionCount} questions.", nameof(submittedQuiz));
        }

        var submittedQuestions = submittedQuiz.Questions;
        if (submittedQuestions.Any(question => question is null))
        {
            throw new ArgumentException("A completed quiz cannot include null questions.", nameof(submittedQuiz));
        }

        var positions = submittedQuestions.Select(question => question.Position).ToArray();
        if (positions.Distinct().Count() != positions.Length)
        {
            throw new ArgumentException("Quiz questions must have unique positions.", nameof(submittedQuiz));
        }

        var canonicalQuestions = repository.GetQuestions(submittedQuiz.Category, positions);
        var completedQuestions = canonicalQuestions
            .Select((canonicalQuestion, index) => ApplySelection(canonicalQuestion, submittedQuestions[index]))
            .ToArray();
        var score = completedQuestions.Count(question =>
            question.Alternatives.Any(alternative => alternative.Selected && alternative.Correct));

        var completedQuiz = new Quiz
        {
            Category = submittedQuiz.Category,
            Questions = completedQuestions,
            Score = score,
            Percentage = (int)Math.Round(score * 100d / completedQuestions.Length, MidpointRounding.AwayFromZero),
            User = submittedQuiz.User.Trim(),
            DateTime = DateTime.UtcNow
        };

        repository.AddQuiz(completedQuiz);
        return completedQuiz;
    }

    public IReadOnlyList<QuizHistoryItem> GetHistory(string user)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(user);

        return repository.GetHistory(user.Trim())
            .OrderBy(quiz => quiz.DateTime)
            .Select(quiz => new QuizHistoryItem
            {
                Category = quiz.Category,
                Score = quiz.Score,
                Percentage = quiz.Percentage,
                DateTime = quiz.DateTime
            })
            .ToArray();
    }

    private static Question ApplySelection(Question canonicalQuestion, Question submittedQuestion)
    {
        if (submittedQuestion.Alternatives is null ||
            submittedQuestion.Alternatives.Length != canonicalQuestion.Alternatives.Length ||
            submittedQuestion.Alternatives.Any(alternative => alternative is null))
        {
            throw new ArgumentException("Submitted alternatives do not match the quiz question.", nameof(submittedQuestion));
        }

        var selectedAlternatives = submittedQuestion.Alternatives.Count(alternative => alternative.Selected);
        if (selectedAlternatives != 1)
        {
            throw new ArgumentException("Exactly one alternative must be selected per question.", nameof(submittedQuestion));
        }

        return new Question
        {
            Position = canonicalQuestion.Position,
            Category = canonicalQuestion.Category,
            Description = canonicalQuestion.Description,
            Alternatives = canonicalQuestion.Alternatives.Select((alternative, index) => new Alternative
            {
                Description = alternative.Description,
                Selected = submittedQuestion.Alternatives[index].Selected,
                Correct = alternative.Correct,
                Explanation = alternative.Explanation
            }).ToArray()
        };
    }
}
