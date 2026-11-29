using Microsoft.AspNetCore.Mvc;

namespace Route.MvcSession01.Controllers;

public class HomeController : Controller
{
    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;

    public HomeController(IConfiguration config, IWebHostEnvironment env)
    {
        _config = config;
        _env = env;
    }

    // Quick Check (Actions) Q1 - A: public => reachable
    public IActionResult Index() => View();

    // Quick Check (MVC) Q4 - HomeController.About() => Views/Home/About.cshtml
    public IActionResult About() => View();

    // Quick Check (Actions) Q1 - B: private => NEVER reachable by URL
    private IActionResult Secret() => View();

    // Quick Check (Actions) Q1 - D: [HttpPost] chooses the verb (GET /Home/Save => 404/405)
    [HttpPost]
    public IActionResult Save() => View();

    // Section 1: environments + appsettings layering
    public IActionResult Settings()
    {
        ViewBag.Environment = _env.EnvironmentName;
        ViewBag.IsDevelopment = _env.IsDevelopment();
        ViewBag.ConnectionString = _config["ConnectionStrings:Default"];
        ViewBag.LogLevel = _config["Logging:LogLevel:Default"];
        return View();
    }

    // Target of app.UseExceptionHandler("/Home/Error")
    public IActionResult Error() => View();

    // Visit /Home/Boom to see the exception handler (the lecture pipeline registers
    // UseExceptionHandler unconditionally, so it also runs in Development).
    public IActionResult Boom() => throw new InvalidOperationException("Demo exception");
}
