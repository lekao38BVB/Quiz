namespace Domain.Models;

public sealed class Quiz
{
    public required string Category { get; init; }

    public required Question[] Questions { get; init; }

    public int Score { get; set; }

    public int Percentage { get; set; }

    public required string User { get; set; }

    public DateTime DateTime { get; set; }
}
