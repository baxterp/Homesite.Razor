using System.ComponentModel.DataAnnotations;
using Homesite.Razor.Services;
using Microsoft.AspNetCore.Mvc;

namespace Homesite.Razor.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OpenAIController(OpenAIService openAIService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OpenAIResponse>> Post(
        [FromBody] OpenAIRequest request,
        CancellationToken cancellationToken)
    {
        var response = await openAIService.GetResponseAsync(request.Prompt, cancellationToken);
        return Ok(new OpenAIResponse(response));
    }
}

public sealed record OpenAIRequest([property: Required] string Prompt);

public sealed record OpenAIResponse(string Response);
