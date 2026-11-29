using Microsoft.AspNetCore.Mvc;

namespace Route.MvcSession01.Controllers;

// ATTRIBUTE ROUTING
// Attribute-routed actions IGNORE the conventional routes:
//   GET /results/json         works
//   GET /Results/GetData      -> 404   (Quick Check Q4)  -> the only URL is /results/data
[Route("results")]
public class ResultsController : Controller
{
    [HttpGet("json")]                       // GET /results/json
    public IActionResult Json()
        => base.Json(new { Id = 1, Name = "Laptop" });

    [HttpGet("status/{code:int}")]          // GET /results/status/418
    public IActionResult Status(int code)
        => StatusCode(code);

    [HttpGet("data")]                       // GET /results/data
    public IActionResult GetData()
        => base.Json(new { Id = 1 });
}
