namespace Domain.Models;

public sealed class QuizTemplate
{
    public required string Category { get; init; }

    public int Questions { get; init; }
}
