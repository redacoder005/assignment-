using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations;

// Fluent API  >  Data Annotations  >  Conventions
public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.ToTable("Plans");

        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Description).IsRequired().HasMaxLength(500);
        builder.Property(p => p.Price).HasPrecision(10, 2);

        // Seed data (the 4 plans from the screenshot)
        var created = new DateTime(2026, 11, 1);
        builder.HasData(
            new Plan { Id = 1, Name = "Basic Plan",    Price = 300,  DurationDays = 30,  IsActive = true,  CreatedAt = created, Description = "Access to gym equipment during staffed hours" },
            new Plan { Id = 2, Name = "Standard Plan", Price = 500,  DurationDays = 60,  IsActive = false, CreatedAt = created, Description = "Includes gym equipment and 2 group classes per week" },
            new Plan { Id = 3, Name = "Premium Plan",  Price = 900,  DurationDays = 90,  IsActive = true,  CreatedAt = created, Description = "Unlimited access to equipment, classes, and sauna" },
            new Plan { Id = 4, Name = "Annual Plan",   Price = 3000, DurationDays = 365, IsActive = true,  CreatedAt = created, Description = "Full year access with personal trainer sessions" }
        );
    }
}
