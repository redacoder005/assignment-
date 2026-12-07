using GymDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymDemo.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.ToTable("Plans");

        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.HasIndex(p => p.Name).IsUnique();

        builder.Property(p => p.Price).HasPrecision(10, 2);
        builder.Property(p => p.Description).HasMaxLength(500);

        
        builder.HasData(
            new Plan { Id = 1, Name = "Basic Monthly",      Price = 700,  DurationDays = 30,  Description = "Full gym floor access during staffed hours.",         IsActive = true },
            new Plan { Id = 2, Name = "Standard Quarterly", Price = 1800, DurationDays = 90,  Description = "Gym floor + group classes, one free PT session.",    IsActive = true },
            new Plan { Id = 3, Name = "Premium Half-Year",  Price = 3200, DurationDays = 180, Description = "Unlimited classes, locker and a monthly body scan.",   IsActive = true },
            new Plan { Id = 4, Name = "Annual Elite",       Price = 5500, DurationDays = 365, Description = "Everything included, 4 PT sessions and guest passes.", IsActive = true },
            new Plan { Id = 5, Name = "Student Monthly",    Price = 450,  DurationDays = 30,  Description = "Off-peak access for students with a valid ID.",        IsActive = false });
    }
}
