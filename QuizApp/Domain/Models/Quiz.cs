namespace Domain.Models;

public sealed class Quiz
{
    public required string Category { get; init; }

    public required Question[] Questions { get; init; }

    public int Score { get; init; }

    public int Percentage { get; init; }

    public required string User { get; init; }

    public DateTime DateTime { get; init; }
}
