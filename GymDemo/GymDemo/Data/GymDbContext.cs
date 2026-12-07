using GymDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace GymDemo.Data;


public class GymDbContext : DbContext
{
    
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Membership> Memberships => Set<Membership>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
    }
}
