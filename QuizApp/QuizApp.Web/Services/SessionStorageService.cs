using System.Text.Json;
using Microsoft.JSInterop;

namespace QuizApp.Web.Services;

public static class SessionStorageKeys
{
    public const string User = "User";
    public const string QuizTemplate = "QuizTemplate";
    public const string CurrentQuiz = "CurrentQuiz";
    public const string QuizProgress = "QuizProgress";
}

public sealed class SessionStorageService(IJSRuntime jsRuntime)
{
    public ValueTask<string?> GetStringAsync(string key)
    {
        return jsRuntime.InvokeAsync<string?>("sessionStorage.getItem", key);
    }

    public async ValueTask<T?> GetAsync<T>(string key)
    {
        var value = await jsRuntime.InvokeAsync<string?>("sessionStorage.getItem", key);
        if (value is null)
        {
            return default;
        }

        return JsonSerializer.Deserialize<T>(value)
            ?? throw new InvalidOperationException($"Session storage value '{key}' is invalid.");
    }

    public ValueTask SetAsync<T>(string key, T value)
    {
        return jsRuntime.InvokeVoidAsync(
            "sessionStorage.setItem",
            key,
            JsonSerializer.Serialize(value));
    }

    public ValueTask SetStringAsync(string key, string value)
    {
        return jsRuntime.InvokeVoidAsync("sessionStorage.setItem", key, value);
    }

    public ValueTask RemoveAsync(string key)
    {
        return jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", key);
    }
}
