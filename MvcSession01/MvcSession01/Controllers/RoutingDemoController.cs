using Microsoft.AspNetCore.Mvc;

namespace Route.MvcSession01.Controllers;


public class RoutingDemoController : Controller
{

    [HttpGet("product/{id:int}")]
    public IActionResult Product(int id)
    {
        return Content($"id = {id}");
    }

    [HttpGet("constraints/min/{id:min(1)}")]                 
    public IActionResult Min(int id) => Content($"id = {id}");

    [HttpGet("constraints/alpha/{name:alpha}")]              
    public IActionResult Alpha(string name) => Content($"name = {name}");

    [HttpGet("constraints/length/{name:length(3,20)}")]      
    public IActionResult Length(string name) => Content($"name = {name}");

    [HttpGet("constraints/date/{date:datetime}")]            
    public IActionResult Date(DateTime date) => Content($"date = {date:yyyy-MM-dd}");
}
