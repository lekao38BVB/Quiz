namespace Domain.Models;

public sealed class Alternative
{
    public required string Description { get; init; }

    public bool Selected { get; set; }

    public bool Correct { get; init; }

    public required string Explanation { get; init; }
}
