using GymDemo.Data;
using GymDemo.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymDemo.Controllers;

public class HomeController : Controller
{
    private readonly GymDbContext _context;

    public HomeController(GymDbContext context) => _context = context;

   
    public async Task<IActionResult> Index()
    {
        var model = new DashboardViewModel
        {
            PlansCount = await _context.Plans.CountAsync(),
            ActivePlansCount = await _context.Plans.CountAsync(p => p.IsActive),
            MembersCount = await _context.Members.CountAsync(),
            MembershipsCount = await _context.Memberships.CountAsync()
        };
        return View(model);
    }

    public IActionResult Error() => Content("Something went wrong.");
}
