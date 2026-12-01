using Homesite.Razor.Helpers;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace Homesite.Razor.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ChatAssistantController(
    IWebHostEnvironment environment,
    ILogger<ChatAssistantController> logger) : ControllerBase
{
    [HttpGet]
    public ActionResult<ChatAssistantModel> Get()
    {
        var model = ChatAssistantHelper.GetChatAssistantData(environment.ContentRootPath);
        if (model is null)
        {
            logger.LogError("Unable to load ChatAssistantModel data from the JSON file.");
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Unable to load chat assistant data");
        }

        return Ok(model);
    }

    [HttpPut]
    public IActionResult Save([FromBody] ChatAssistantModel model)
    {
        if (!ChatAssistantHelper.SaveChatAssistantData(environment.ContentRootPath, model))
        {
            logger.LogError("Unable to save ChatAssistantModel data to the JSON file.");
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Unable to save chat assistant data");
        }

        return NoContent();
    }
}
