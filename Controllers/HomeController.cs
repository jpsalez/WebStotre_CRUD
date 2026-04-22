using Microsoft.AspNetCore.Mvc;
namespace WebStore.Controllers;


[ApiController]
[Route("")]
public class HomeController : ControllerBase
{

    [HttpGet("")]
    public IActionResult Get()
    {

        return Ok();
    }
}




