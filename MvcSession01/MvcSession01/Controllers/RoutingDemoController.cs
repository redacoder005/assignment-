using Microsoft.AspNetCore.Mvc;

namespace Route.MvcSession01.Controllers;

// Routing constraints + Quick Check Q3 of the Routing section.
public class RoutingDemoController : Controller
{
    // /product/5    -> "id = 5"
    // /product/abc  -> 404 (constraint {id:int} fails => the route does not match)
    [HttpGet("product/{id:int}")]
    public IActionResult Product(int id)
    {
        return Content($"id = {id}");
    }

    [HttpGet("constraints/min/{id:min(1)}")]                 // >= 1     (/constraints/min/0 -> 404)
    public IActionResult Min(int id) => Content($"id = {id}");

    [HttpGet("constraints/alpha/{name:alpha}")]              // letters only
    public IActionResult Alpha(string name) => Content($"name = {name}");

    [HttpGet("constraints/length/{name:length(3,20)}")]      // 3-20 chars
    public IActionResult Length(string name) => Content($"name = {name}");

    [HttpGet("constraints/date/{date:datetime}")]            // /constraints/date/2026-11-30
    public IActionResult Date(DateTime date) => Content($"date = {date:yyyy-MM-dd}");
}
