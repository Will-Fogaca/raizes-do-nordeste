using Microsoft.AspNetCore.Mvc;

namespace RaizesDoNordeste.Api.Controllers;

[Route("api")]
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
}