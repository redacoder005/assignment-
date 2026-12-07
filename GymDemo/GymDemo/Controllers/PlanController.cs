using GymDemo.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymDemo.Controllers;

public class PlanController : Controller
{
  
    private readonly GymDbContext _context;

    public PlanController(GymDbContext context)
    {
        _context = context;
    }

   
    public async Task<IActionResult> Index()
    {
        var plans = await _context.Plans
            .AsNoTracking()                       
            .OrderByDescending(p => p.IsActive)   
            .ThenBy(p => p.Price)
            .ToListAsync();

        return View(plans);                      
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan is null) return NotFound();

        plan.IsActive = !plan.IsActive;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
