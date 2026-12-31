using Microsoft.AspNetCore.Mvc;
using RaizesDoNordeste.Api.Localization;
using RaizesNordeste.Domain.Errors;

namespace RaizesDoNordeste.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            name = "Raízes do Nordeste API",
            description = "API para gerenciamento de uma rede de franquias de culinária nordestina.",
            version = "1.0.0",
            status = "Running",
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
        });
    }

    [HttpGet("test-localization")]
    public IActionResult TestLocalization([FromServices] IMessageResolver messageResolver)
    {
        var code = ErrorCodes.Profiles.NameRequired;

        return Ok(new
        {
            Code = code,
            Message = messageResolver.Resolve(code)
        });
    }

}