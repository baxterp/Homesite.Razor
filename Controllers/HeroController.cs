using Homesite.Razor.Helpers;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace Homesite.Razor.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HeroController(
    IWebHostEnvironment environment,
    ILogger<HeroController> logger) : ControllerBase
{
    [HttpGet]
    public ActionResult<HeroModel> Get()
    {
        var model = HeroHelper.GetHeroData(environment.ContentRootPath);
        if (model is null)
        {
            logger.LogError("Unable to load HeroModel data from the JSON file.");
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Unable to load hero data");
        }

        return Ok(model);
    }

    [HttpPut]
    public IActionResult Save([FromBody] HeroModel model)
    {
        if (!HeroHelper.SaveHeroData(environment.ContentRootPath, model))
        {
            logger.LogError("Unable to save HeroModel data to the JSON file.");
            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Unable to save hero data");
        }

        return NoContent();
    }
}
