using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace Route.MvcSession01.Controllers;

// One action per row of the "Action Results" table
// plus the "IActionResult" examples.
public class ActionResultsController : Controller
{
    public IActionResult Index() => View();

    // View(model)  ->  ViewResult  ->  HTML from a .cshtml view
    public IActionResult Page() => View();

    // PartialView()  ->  PartialViewResult  ->  part of a page (no layout)
    public IActionResult Partial() => PartialView("_Hello");

    // Content("text")  ->  ContentResult  ->  plain text
    public IActionResult Text() => Content("Hello from ContentResult");

    // Json(obj)  ->  JsonResult  ->  JSON (property names become camelCase: Id -> id)
    public IActionResult JsonData() => Json(new { Id = 1, Name = "Laptop" });

    // RedirectToAction("Index")  ->  302 -> another action
    public IActionResult ToIndex() => RedirectToAction("Index");

    // Redirect(url)  ->  302 -> any URL
    public IActionResult ToExternal() => Redirect("https://learn.microsoft.com/aspnet/core/mvc/overview");

    // NotFound() / BadRequest() / Ok()  ->  404 / 400 / 200
    public IActionResult NotFoundDemo()   => NotFound();
    public IActionResult BadRequestDemo() => BadRequest();
    public IActionResult OkDemo()         => Ok();

    // StatusCode(418)  ->  any status code
    public IActionResult Teapot() => StatusCode(418);

    // File(bytes, type, name)  ->  FileResult  ->  the browser DOWNLOADS it
    public IActionResult Download()
    {
        var bytes = Encoding.UTF8.GetBytes("This is the report content.");
        return File(bytes, "text/plain", "report.txt");
    }

    // ---- IActionResult, option 1: specific return type ----
    // can ONLY return JSON
    public JsonResult GetProduct()
        => Json(new { Id = 1, Name = "Laptop" });

    // ---- IActionResult, option 2 ----
    // The result depends on a condition -> need the common type IActionResult
    //   /ActionResults/Product/200 -> 404
    //   /ActionResults/Product/42  -> 302 to Index
    //   /ActionResults/Product/7   -> JSON
    public IActionResult Product(int id)
    {
        if (id > 100) return NotFound();
        if (id == 42) return RedirectToAction("Index");
        return Json(new { Id = id });
    }
}
