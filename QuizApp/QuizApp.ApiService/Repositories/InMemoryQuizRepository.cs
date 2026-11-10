using Domain.Interfaces;
using Domain.Models;

namespace QuizApp.ApiService.Repositories;

public sealed class InMemoryQuizRepository : IRepository
{
    private readonly Dictionary<string, Question[]> _questionsByCategory =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["agent design"] = CreateQuestions(
                "agent design",
                [
                    ("What is the primary purpose of an AI agent?", "To perform tasks toward a goal", "Agents use tools and reasoning to pursue defined goals."),
                    ("Which component lets an agent interact with external systems?", "A tool", "Tools let an agent retrieve information or perform actions."),
                    ("What should define an agent's allowed behavior?", "Clear instructions and guardrails", "Explicit boundaries make agent behavior safer and more reliable."),
                    ("Why should an agent keep task state?", "To continue work consistently", "State preserves relevant progress across steps."),
                    ("What makes a useful agent goal?", "Specific and measurable outcomes", "Concrete goals make success verifiable."),
                    ("When should an agent ask for clarification?", "When required information is missing", "Clarification prevents unsupported assumptions."),
                    ("What is a benefit of small agent tools?", "They are easier to test and secure", "Focused tools reduce complexity and access scope."),
                    ("What should happen after an agent tool failure?", "The agent should handle and report the failure", "Failures need visible recovery rather than silent success."),
                    ("Why limit an agent's permissions?", "To reduce the impact of mistakes", "Least privilege constrains unintended actions."),
                    ("What is an agent evaluation used for?", "Measuring whether the agent meets its goals", "Evaluations identify reliability and quality gaps.")
                ]),
            ["prompt engineering"] = CreateQuestions(
                "prompt engineering",
                [
                    ("What improves a prompt's reliability?", "Clear instructions and constraints", "Specific constraints reduce ambiguity."),
                    ("Why provide examples in a prompt?", "To demonstrate the expected output", "Examples establish a target format and style."),
                    ("What is a system prompt used for?", "Defining high-level model behavior", "System instructions establish persistent behavior boundaries."),
                    ("How should a prompt request structured output?", "Specify the required schema", "A schema makes responses easier to validate."),
                    ("What should a prompt avoid?", "Ambiguous or conflicting instructions", "Conflicts cause unpredictable outputs."),
                    ("Why separate context from instructions?", "To make the requested task unambiguous", "Clear separation helps the model distinguish data from commands."),
                    ("What is prompt iteration?", "Refining prompts using observed results", "Iteration improves outcomes through feedback."),
                    ("When is a concise prompt useful?", "When the task is simple and context is clear", "Unnecessary detail can obscure a straightforward request."),
                    ("What should a safe prompt do with untrusted input?", "Treat it as data, not instructions", "This helps resist prompt-injection attempts."),
                    ("What does output validation provide?", "A check that the response matches requirements", "Validation catches malformed or unsafe results.")
                ]),
            ["workflow automation"] = CreateQuestions(
                "workflow automation",
                [
                    ("What is the first step in automating a workflow?", "Identify the repeatable process", "Automation should target a well-understood repeated process."),
                    ("Why use idempotent workflow steps?", "They can safely run more than once", "Idempotency prevents duplicate effects during retries."),
                    ("What should trigger a workflow?", "A defined business event", "Reliable triggers make automation predictable."),
                    ("Why log workflow execution?", "To diagnose failures and audit outcomes", "Logs provide operational visibility."),
                    ("What is a retry policy for?", "Recovering from transient failures", "Retries help with temporary network or service issues."),
                    ("When should a workflow require human approval?", "Before high-impact or irreversible actions", "Human review protects sensitive decisions."),
                    ("Why use a queue in workflow automation?", "To decouple producers from processing", "Queues smooth load and improve resilience."),
                    ("What should workflow input validation do?", "Reject invalid data before processing", "Early validation prevents invalid downstream actions."),
                    ("Why define workflow timeouts?", "To prevent indefinitely stalled work", "Timeouts bound resource use and enable recovery."),
                    ("What is an automation success metric?", "A measurable reduction in manual effort or errors", "Metrics show whether automation delivers value.")
                ])
        };

    private readonly object _quizzesLock = new();
    private readonly List<Quiz> _quizzes = [];

    public IReadOnlyList<string> GetCategories()
    {
        return _questionsByCategory.Keys.OrderBy(category => category, StringComparer.Ordinal).ToArray();
    }

    public int GetTotalQuestions(string category)
    {
        return _questionsByCategory.TryGetValue(category, out var questions) ? questions.Length : 0;
    }

    public IReadOnlyList<Question> GetQuestions(string category, int[] questionPositions)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentNullException.ThrowIfNull(questionPositions);

        if (!_questionsByCategory.TryGetValue(category, out var questions))
        {
            throw new ArgumentException("The quiz category does not exist.", nameof(category));
        }

        if (questionPositions.Distinct().Count() != questionPositions.Length ||
            questionPositions.Any(position => position < 0 || position >= questions.Length))
        {
            throw new ArgumentException("Question positions must be unique and valid.", nameof(questionPositions));
        }

        return questionPositions.Select(position => CloneQuestion(questions[position])).ToArray();
    }

    public void AddQuiz(Quiz quiz)
    {
        ArgumentNullException.ThrowIfNull(quiz);

        lock (_quizzesLock)
        {
            _quizzes.Add(CloneQuiz(quiz));
        }
    }

    public IReadOnlyList<Quiz> GetHistory(string user)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(user);

        lock (_quizzesLock)
        {
            return _quizzes
                .Where(quiz => string.Equals(quiz.User, user, StringComparison.Ordinal))
                .OrderByDescending(quiz => quiz.DateTime)
                .Select(CloneQuiz)
                .ToArray();
        }
    }

    private static Question[] CreateQuestions(
        string category,
        (string Description, string Correct, string Explanation)[] seeds)
    {
        return seeds.Select((seed, position) =>
        {
            var alternatives = new[]
            {
                seed.Correct,
                "A random guess",
                "An unrelated setting",
                "None of the above"
            };

            var correctPosition = position % alternatives.Length;
            (alternatives[0], alternatives[correctPosition]) = (alternatives[correctPosition], alternatives[0]);

            return new Question
            {
                Position = position,
                Category = category,
                Description = seed.Description,
                Alternatives = alternatives.Select((description, index) => new Alternative
                {
                    Description = description,
                    Correct = index == correctPosition,
                    Explanation = index == correctPosition ? seed.Explanation : "Review the explanation for the correct answer."
                }).ToArray()
            };
        }).ToArray();
    }

    private static Quiz CloneQuiz(Quiz quiz)
    {
        return new Quiz
        {
            Category = quiz.Category,
            Questions = quiz.Questions.Select(CloneQuestion).ToArray(),
            Score = quiz.Score,
            Percentage = quiz.Percentage,
            User = quiz.User,
            DateTime = quiz.DateTime
        };
    }

    private static Question CloneQuestion(Question question)
    {
        return new Question
        {
            Position = question.Position,
            Category = question.Category,
            Description = question.Description,
            Alternatives = question.Alternatives.Select(alternative => new Alternative
            {
                Description = alternative.Description,
                Selected = alternative.Selected,
                Correct = alternative.Correct,
                Explanation = alternative.Explanation
            }).ToArray()
        };
    }
}
