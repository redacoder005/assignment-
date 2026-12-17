using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;


public class PlanRepository : IPlanRepository
{
    private readonly GymDbContext _dbContext;

    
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
        
        return _dbContext.Plans.Find(id);
    }

    public void Update(Plan plan)
    {
        _dbContext.Plans.Update(plan);
        _dbContext.SaveChanges();
    }
}
