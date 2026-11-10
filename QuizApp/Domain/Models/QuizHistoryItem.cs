namespace Domain.Models;

public sealed class QuizHistoryItem
{
    public required string Category { get; init; }

    public int Score { get; init; }

    public int Percentage { get; init; }

    public DateTime DateTime { get; init; }
}
