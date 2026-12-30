using System.Net.Http.Json;
using System.Text.Json;

namespace Mastery.Services;

public class GroqService(HttpClient httpClient)
{
    public async Task<string> GenerateAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            model = "openai/gpt-oss-120b",
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = prompt
                }
            }
        };

        var response = await httpClient.PostAsJsonAsync(
            "chat/completions",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<JsonElement>(
                cancellationToken: cancellationToken);

        return result
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "";
    }

    public async Task<string> GenerateAsync(
        List<Message> prompts,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            model = "openai/gpt-oss-120b",
            messages = prompts
        };

        var response = await httpClient.PostAsJsonAsync(
            "chat/completions",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<JsonElement>(
                cancellationToken: cancellationToken);

        return result
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "";
    }
}

public record Message(string role, string content);