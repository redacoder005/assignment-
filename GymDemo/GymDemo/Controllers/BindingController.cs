using GymDemo.Data;
using GymDemo.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymDemo.Controllers;


public class BindingController : Controller
{
    public IActionResult Index() => View();

   
    public IActionResult Details(int id, string? sort)
    {
        var vm = new BindingResultViewModel
        {
            Title = "Details(int id, string sort)",
            Request = Request.Path + Request.QueryString,
            Rows =
            {
                new("Route / Query (default search)", "id", id.ToString()),
                new("Route / Query (default search)", "sort", sort ?? "(null)")
            }
        };
        FillValidation(vm);
        return View("Result", vm);
    }

    public IActionResult Sources(
        [FromRoute] int id,
        [FromQuery] string? sort,
        [FromHeader(Name = "User-Agent")] string? userAgent,
        [FromServices] GymDbContext db)          
    {
        var vm = new BindingResultViewModel
        {
            Title = "Sources([FromRoute], [FromQuery], [FromHeader], [FromServices])",
            Request = Request.Path + Request.QueryString,
            Rows =
            {
                new("[FromRoute]",    "id",         id.ToString()),
                new("[FromQuery]",    "sort",       sort ?? "(null)"),
                new("[FromHeader]",   "User-Agent", userAgent ?? "(null)"),
                new("[FromServices]", "db",         db.GetType().Name + " (resolved from DI)")
            }
        };
        FillValidation(vm);
        return View("Result", vm);
    }

   
    [HttpGet]
    public IActionResult Form() => View();

    
    [HttpPost]
    public IActionResult Form([FromForm] PersonInput input)
    {
        var vm = new BindingResultViewModel
        {
            Title = "Form([FromForm] PersonInput input)",
            Request = "POST " + Request.Path,
            Rows =
            {
                new("[FromForm]", "input.Name", input.Name),
                new("[FromForm]", "input.Age", input.Age.ToString()),
                new("[FromForm]", "input.Interests", input.Interests.Count == 0
                    ? "(empty list)"
                    : string.Join(", ", input.Interests))
            }
        };
        FillValidation(vm);
        return View("Result", vm);
    }

    private void FillValidation(BindingResultViewModel vm)
    {
        vm.IsValid = ModelState.IsValid;
        vm.Errors = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();
    }
}
