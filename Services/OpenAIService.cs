using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DomainSecrestsStore.Client;

namespace Homesite.Razor.Services;

public sealed class OpenAIService(HttpClient httpClient, IConfiguration configuration, ISecretProvider secretProvider)
{
    private const string ResponsesEndpoint = "https://api.openai.com/v1/responses";
    private const string DefaultModel = "gpt-5.2";

    public async Task<string> GetResponseAsync(string prompt, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);

        //var apiKey = configuration["OpenAI:ApiKey"];
        var apiKey = await secretProvider.GetSecretAsync("OPENAI", cancellationToken);

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("Configure the OpenAI API key using the 'OpenAI:ApiKey' setting.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, ResponsesEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = JsonContent.Create(new
        {
            model = configuration["OpenAI:Model"] ?? DefaultModel,
            input = prompt
        });

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(responseStream, cancellationToken: cancellationToken);

        var outputText = new List<string>();
        if (document.RootElement.TryGetProperty("output", out var output))
        {
            foreach (var item in output.EnumerateArray())
            {
                if (!item.TryGetProperty("content", out var content))
                {
                    continue;
                }

                foreach (var contentItem in content.EnumerateArray())
                {
                    if (contentItem.TryGetProperty("type", out var type) &&
                        type.GetString() == "output_text" &&
                        contentItem.TryGetProperty("text", out var text))
                    {
                        outputText.Add(text.GetString() ?? string.Empty);
                    }
                }
            }
        }

        if (outputText.Count == 0)
        {
            throw new InvalidOperationException("The OpenAI response did not contain any output text.");
        }

        return string.Join(Environment.NewLine, outputText);
    }
}
