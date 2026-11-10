namespace Domain.Models;

public sealed class Question
{
    public required string Category { get; init; }

    public required string Description { get; init; }

    public required Alternative[] Alternatives { get; init; }
}
