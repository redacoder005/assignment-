using GymManagement.Repositories;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class PlanController : Controller
{
    
    private readonly IPlanRepository _planRepository;

    
    public PlanController(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }

   
    public IActionResult Index()
    {
        var plans = _planRepository.GetAll();
        return View(plans);              
    }

    
    [HttpGet]
    public IActionResult Edit(int id)
    {
        
        if (id <= 0)
            return BadRequest();

       
        var plan = _planRepository.GetById(id);

        
        if (plan is null)
            return NotFound();

      
        var model = new UpdatePlanViewModel
        {
            PlanName = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };

       
        ViewData["Title"] = "Edit plan";  
        ViewBag.MaxDays = 365;           

        return View(model);
    }

  
    [HttpPost]                    
    [ValidateAntiForgeryToken]      
    public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)  
    {
        var plan = _planRepository.GetById(id);
        if (plan is null)
            return NotFound();

       
        if (!plan.IsActive)
            ModelState.AddModelError("", "Inactive plans can't be edited.");

        
        if (!ModelState.IsValid)
        {
            model.PlanName = plan.Name;      
            ViewData["Title"] = "Edit plan";
            ViewBag.MaxDays = 365;
            return View(model);             
        }

       
        plan.Description = model.Description;
        plan.DurationDays = model.DurationDays;
        plan.Price = model.Price;
        plan.UpdatedAt = DateTime.Now;

        _planRepository.Update(plan);

        TempData["Success"] = $"Plan '{plan.Name}' updated successfully";   

       
        return RedirectToAction(nameof(Index));
    }

  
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
