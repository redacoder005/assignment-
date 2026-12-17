using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

// The ONE class that knows EF Core. All Plans data code lives here (the S in SOLID).
public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _dbContext;

    // No "new GymDbContext()" - we just ASK for it in the constructor.
    // The container creates it, injects it, and disposes it when the request ends.
    public PlanRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<Plan> GetAll()
    {
        return _dbContext.Plans.OrderBy(p => p.Id).ToList();
    }

    public Plan? GetById(int id)
    {
        // Find searches by primary key. Returns null when nothing matches.
        return _dbContext.Plans.Find(id);
    }

    public void Update(Plan plan)
    {
        _dbContext.Plans.Update(plan);
        _dbContext.SaveChanges();
    }
}
