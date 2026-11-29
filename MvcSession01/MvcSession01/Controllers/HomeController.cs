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


    public IActionResult Index() => View();

    
    public IActionResult About() => View();

    
    private IActionResult Secret() => View();

    
    [HttpPost]
    public IActionResult Save() => View();

    
    public IActionResult Settings()
    {
        ViewBag.Environment = _env.EnvironmentName;
        ViewBag.IsDevelopment = _env.IsDevelopment();
        ViewBag.ConnectionString = _config["ConnectionStrings:Default"];
        ViewBag.LogLevel = _config["Logging:LogLevel:Default"];
        return View();
    }

    
    public IActionResult Error() => View();

    // Visit /Home/Boom to see the exception handler (the lecture pipeline registers
    // UseExceptionHandler unconditionally, so it also runs in Development).
    public IActionResult Boom() => throw new InvalidOperationException("Demo exception");
}
