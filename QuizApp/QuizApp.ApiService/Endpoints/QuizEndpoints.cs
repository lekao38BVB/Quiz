using Domain.Models;
using QuizApp.ApiService.Services;

namespace QuizApp.ApiService.Endpoints;

public static class QuizEndpoints
{
    public static IEndpointRouteBuilder MapQuizEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/quiz").WithTags("Quiz");

        group.MapGet("/templates", (QuizService service) => Results.Ok(service.GetTemplates()));
        group.MapGet("/history", IResult (string user, QuizService service) =>
        {
            try
            {
                return Results.Ok(service.GetHistory(user));
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(new { error = exception.Message });
            }
        });

        group.MapPost("", IResult (QuizTemplate quizTemplate, QuizService service) =>
        {
            try
            {
                return Results.Ok(service.StartQuiz(quizTemplate));
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(new { error = exception.Message });
            }
        });

        group.MapPost("/finish", IResult (Quiz quiz, QuizService service) =>
        {
            try
            {
                return Results.Ok(service.FinishQuiz(quiz));
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(new { error = exception.Message });
            }
        });

        return app;
    }
}
