using GymManagement.Data;
using GymManagement.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
//  1) REGISTER services  (the "Register" step of the DI container)
// ============================================================

builder.Services.AddControllersWithViews();

// DbContext: the connection string now comes from appsettings.json.
// AddDbContext registers GymDbContext as SCOPED (one object per HTTP request).
builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository: "when someone asks for IPlanRepository, give them a PlanRepository".
// SCOPED, because the repository uses the (scoped) DbContext.
// Tomorrow: change ONLY this line to use CachedPlanRepository - no controller changes.
builder.Services.AddScoped<IPlanRepository, PlanRepository>();

// Forget a registration? You get:
//   "Unable to resolve service for type '...' while attempting to activate 'PlanController'"

var app = builder.Build();

// ============================================================
//  Create the database + seed the plans (demo only, no migrations needed)
// ============================================================
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
    dbContext.Database.EnsureCreated();
}

// ============================================================
//  2) The pipeline (same as Session 01)
// ============================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
