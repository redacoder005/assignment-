using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace Route.MvcSession01.Controllers;


public class ActionResultsController : Controller
{
    public IActionResult Index() => View();

    
    public IActionResult Page() => View();

    
    public IActionResult Partial() => PartialView("_Hello");

   
    public IActionResult Text() => Content("Hello from ContentResult");

   
    public IActionResult JsonData() => Json(new { Id = 1, Name = "Laptop" });

  
    public IActionResult ToIndex() => RedirectToAction("Index");

   
    public IActionResult ToExternal() => Redirect("https://learn.microsoft.com/aspnet/core/mvc/overview");

    
    public IActionResult NotFoundDemo()   => NotFound();
    public IActionResult BadRequestDemo() => BadRequest();
    public IActionResult OkDemo()         => Ok();

   
    public IActionResult Teapot() => StatusCode(418);

    
    public IActionResult Download()
    {
        var bytes = Encoding.UTF8.GetBytes("This is the report content.");
        return File(bytes, "text/plain", "report.txt");
    }

 
    public JsonResult GetProduct()
        => Json(new { Id = 1, Name = "Laptop" });

  
    public IActionResult Product(int id)
    {
        if (id > 100) return NotFound();
        if (id == 42) return RedirectToAction("Index");
        return Json(new { Id = id });
    }
}
