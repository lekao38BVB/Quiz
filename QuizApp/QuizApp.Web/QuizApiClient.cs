using System.Net.Http.Json;
using Domain.Models;

namespace QuizApp.Web;

public sealed class QuizApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<QuizTemplate>> GetTemplatesAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<QuizTemplate[]>("/quiz/templates", cancellationToken) ?? [];
    }

    public Task<Quiz> StartQuizAsync(QuizTemplate quizTemplate, CancellationToken cancellationToken = default)
    {
        return PostForQuizAsync("/quiz", quizTemplate, cancellationToken);
    }

    public Task<Quiz> FinishQuizAsync(Quiz quiz, CancellationToken cancellationToken = default)
    {
        return PostForQuizAsync("/quiz/finish", quiz, cancellationToken);
    }

    public async Task<IReadOnlyList<QuizHistoryItem>> GetHistoryAsync(
        string user,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(user);

        var endpoint = $"/quiz/history?user={Uri.EscapeDataString(user)}";
        return await httpClient.GetFromJsonAsync<QuizHistoryItem[]>(endpoint, cancellationToken) ?? [];
    }

    private async Task<Quiz> PostForQuizAsync<TRequest>(
        string endpoint,
        TRequest request,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync(endpoint, request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Quiz>(cancellationToken)
            ?? throw new InvalidOperationException("The quiz service returned an empty response.");
    }
}
