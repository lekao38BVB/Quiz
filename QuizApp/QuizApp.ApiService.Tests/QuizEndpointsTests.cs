using System.Net.Http.Json;
using Domain.Models;
using Microsoft.AspNetCore.Mvc.Testing;

namespace QuizApp.ApiService.Tests;

public sealed class QuizEndpointsTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task QuizEndpoints_RunTheTemplateStartAndFinishFlow()
    {
        using var client = factory.CreateClient();

        var templates = await client.GetFromJsonAsync<QuizTemplate[]>("/quiz/templates");
        var template = Assert.Single(templates!, candidate => candidate.Category == "agent design");

        using var startResponse = await client.PostAsJsonAsync("/quiz", template);
        startResponse.EnsureSuccessStatusCode();
        var startedQuiz = await startResponse.Content.ReadFromJsonAsync<Quiz>();
        Assert.NotNull(startedQuiz);
        Assert.Equal(5, startedQuiz.Questions.Length);

        foreach (var question in startedQuiz.Questions)
        {
            foreach (var alternative in question.Alternatives)
            {
                alternative.Selected = alternative.Correct;
            }
        }

        startedQuiz.User = "Ada";
        using var finishResponse = await client.PostAsJsonAsync("/quiz/finish", startedQuiz);
        finishResponse.EnsureSuccessStatusCode();
        var completedQuiz = await finishResponse.Content.ReadFromJsonAsync<Quiz>();

        Assert.NotNull(completedQuiz);
        Assert.Equal(5, completedQuiz.Score);
        Assert.Equal(100, completedQuiz.Percentage);
        Assert.NotEqual(default, completedQuiz.DateTime);
    }
}
