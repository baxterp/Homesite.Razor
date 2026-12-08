using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Homesite.Razor.Helpers;
using Homesite.Razor.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace Homesite.Razor.Controllers;

[ApiController]
public sealed class OpenAIController(
    OpenAIService openAIService,
    IWebHostEnvironment environment,
    ILogger<OpenAIController> logger) : ControllerBase
{
    [HttpPost]
    [Route("api/OpenAI/GetResponse")]
    public async Task<ActionResult<OpenAIResponse>> Post(
        [FromBody] OpenAIRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var assistantModel = ChatAssistantHelper.GetChatAssistantData(environment.ContentRootPath, request.IsChatAssistant);
            if (assistantModel is null || string.IsNullOrWhiteSpace(assistantModel.ChatAssistantPrompt))
            {
                logger.LogError("Unable to load a valid chat assistant prompt.");
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Chat assistant is not configured",
                    detail: "The assistant prompt could not be loaded. Check the server configuration and logs.");
            }

            var prompt = $"{assistantModel.ChatAssistantPrompt}\n\nConversation:\n{request.Prompt}";
            var response = await openAIService.GetResponseAsync(prompt, cancellationToken);
            return Ok(new OpenAIResponse(response));
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "The OpenAI provider request failed with status {StatusCode}.", exception.StatusCode);
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "OpenAI request failed",
                detail: "The OpenAI provider request failed. Check the server logs and verify the configured API key and model.");
        }
        catch (JsonException exception)
        {
            logger.LogError(exception, "The OpenAI provider returned an invalid response.");
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Invalid OpenAI response",
                detail: "The OpenAI provider returned an invalid response. Check the server logs.");
        }
        catch (InvalidOperationException exception)
        {
            logger.LogError(exception, "The OpenAI service is not configured or returned no text.");
            return Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "OpenAI service unavailable",
                detail: "The OpenAI service is not configured correctly. Check the server logs and OpenAI configuration.");
        }
    }
}

public sealed class OpenAIRequest
{
    [Required]
    public string Prompt { get; init; } = string.Empty;

    [Required]
    public bool IsChatAssistant { get; init; } = true;
}

public sealed record OpenAIResponse(string Response);
