using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Data;

public class GymDbContext : DbContext
{
    // The DI container builds the options (connection string, provider) and passes them in.
    // That is why there is NO OnConfiguring with a hard-coded connection string anymore.
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
    {
    }

    public DbSet<Plan> Plans => Set<Plan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration<T> class (PlanConfiguration, ...)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
    }
}
