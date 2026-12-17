using GymManagement.Repositories;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class PlanController : Controller
{
    // The controller depends on the INTERFACE, never on PlanRepository (DIP).
    private readonly IPlanRepository _planRepository;

    // Dependency Injection: ASP.NET Core reads this constructor and passes the repository in.
    // Chain built for every request:
    //   PlanController -> IPlanRepository (PlanRepository) -> GymDbContext -> DbContextOptions
    public PlanController(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }

    // GET /Plan
    public IActionResult Index()
    {
        var plans = _planRepository.GetAll();
        return View(plans);               // Model = List<Plan>
    }

    // ============================================================
    //  EDIT - GET : show the form already filled
    // ============================================================
    // GET /Plan/Edit/3
    [HttpGet]
    public IActionResult Edit(int id)
    {
        // 1) Validate the input: an id of 0 or less can never exist
        if (id <= 0)
            return BadRequest();

        // 2) Find(id) searches by primary key
        var plan = _planRepository.GetById(id);

        // 3) Handle "not found" - never crash on null
        if (plan is null)
            return NotFound();

        // 4) Copy the entity into a ViewModel and pass THAT to the view
        var model = new UpdatePlanViewModel
        {
            PlanName = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };

        // Small extras for the view: ViewData / ViewBag (the main data stays in the Model)
        ViewData["Title"] = "Edit plan";   // read in the view with ViewData["Title"]
        ViewBag.MaxDays = 365;             // same storage, dynamic syntax: @ViewBag.MaxDays

        return View(model);
    }

    // ============================================================
    //  EDIT - POST : save the changes
    // ============================================================
    // POST /Plan/Edit/3
    [HttpPost]                      // 1) only answers POST
    [ValidateAntiForgeryToken]      //    rejects the request (400) if the token is missing/wrong
    public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)   // 2) id comes from the URL, not the form
    {
        var plan = _planRepository.GetById(id);
        if (plan is null)
            return NotFound();

        // A business rule -> ModelOnly error (key = "")
        if (!plan.IsActive)
            ModelState.AddModelError("", "Inactive plans can't be edited.");

        // 3) Validate first: the [Required]/[Range] rules were already checked by model binding
        if (!ModelState.IsValid)
        {
            model.PlanName = plan.Name;      // the name is display-only, always take it from the database
            ViewData["Title"] = "Edit plan";
            ViewBag.MaxDays = 365;
            return View(model);              // same form + error messages
        }

        // 4) Copy ONLY the allowed fields
        plan.Description = model.Description;
        plan.DurationDays = model.DurationDays;
        plan.Price = model.Price;
        plan.UpdatedAt = DateTime.Now;

        _planRepository.Update(plan);

        TempData["Success"] = $"Plan '{plan.Name}' updated successfully";   // survives the redirect

        // 5) PRG: Post -> Redirect -> Get   (F5 can't resubmit the form)
        return RedirectToAction(nameof(Index));
    }

    // ============================================================
    //  Activate / Deactivate buttons of the plan cards
    // ============================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleStatus(int id)
    {
        var plan = _planRepository.GetById(id);
        if (plan is null)
            return NotFound();

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.Now;
        _planRepository.Update(plan);

        TempData["Success"] = plan.IsActive
            ? $"Plan '{plan.Name}' activated"
            : $"Plan '{plan.Name}' deactivated";

        return RedirectToAction(nameof(Index));
    }
}
