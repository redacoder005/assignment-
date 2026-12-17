using GymManagement.Models;

namespace GymManagement.Repositories;

// The CONTRACT. The controller only knows this interface (the D in SOLID).
public interface IPlanRepository
{
    List<Plan> GetAll();
    Plan? GetById(int id);
    void Update(Plan plan);
}
