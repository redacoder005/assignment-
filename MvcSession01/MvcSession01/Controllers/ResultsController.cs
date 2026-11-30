using Microsoft.AspNetCore.Mvc;

namespace Route.MvcSession01.Controllers;


[Route("results")]
public class ResultsController : Controller
{
    [HttpGet("json")]                       
    public IActionResult Json()
        => base.Json(new { Id = 1, Name = "Laptop" });

    [HttpGet("status/{code:int}")]          
    public IActionResult Status(int code)
        => StatusCode(code);

    [HttpGet("data")]                       
    public IActionResult GetData()
        => base.Json(new { Id = 1 });
}
