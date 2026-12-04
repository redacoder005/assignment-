using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LearningPlatform.Configurations
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Title).IsRequired().HasMaxLength(200);
            builder.Property(c => c.Description).HasMaxLength(1000); // optional
            builder.Property(c => c.Price).IsRequired().HasPrecision(10, 2);
            builder.Property(c => c.Level).IsRequired();
            builder.Property(c => c.IsPublished).IsRequired();
            // PublishedDate is DateTime? so it is optional automatically

            // Instructor 1 ---- M Course
            builder.HasOne(c => c.Instructor)
                   .WithMany(i => i.Courses)
                   .HasForeignKey(c => c.InstructorId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Category 1 ---- M Course
            builder.HasOne(c => c.Category)
                   .WithMany(cat => cat.Courses)
                   .HasForeignKey(c => c.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Course
                {
                    Id = 1,
                    Title = "C# Fundamentals",
                    Description = "Learn C# from scratch.",
                    Price = 49.99m,
                    Level = CourseLevel.Beginner,
                    IsPublished = true,
                    PublishedDate = new DateTime(2026, 1, 10),
                    InstructorId = 1,
                    CategoryId = 1
                },
                new Course
                {
                    Id = 2,
                    Title = "ASP.NET Core Web API",
                    Description = "Build REST APIs with ASP.NET Core.",
                    Price = 89.99m,
                    Level = CourseLevel.Intermediate,
                    IsPublished = true,
                    PublishedDate = new DateTime(2026, 2, 15),
                    InstructorId = 1,
                    CategoryId = 3
                },
                new Course
                {
                    Id = 3,
                    Title = "Advanced EF Core",
                    Description = "Deep dive into Entity Framework Core.",
                    Price = 119.99m,
                    Level = CourseLevel.Advanced,
                    IsPublished = true,
                    PublishedDate = new DateTime(2026, 3, 1),
                    InstructorId = 2,
                    CategoryId = 3
                },
                new Course
                {
                    Id = 4,
                    Title = "SQL Server for Developers",
                    Description = null,
                    Price = 69.99m,
                    Level = CourseLevel.Intermediate,
                    IsPublished = false,
                    PublishedDate = null,        // not published yet
                    InstructorId = 2,
                    CategoryId = 2
                },
                new Course
                {
                    Id = 5,
                    Title = "UI Design Basics",
                    Description = "Principles of good interface design.",
                    Price = 39.99m,
                    Level = CourseLevel.Beginner,
                    IsPublished = true,
                    PublishedDate = new DateTime(2026, 4, 5),
                    InstructorId = 3,
                    CategoryId = 5
                },
                new Course
                {
                    Id = 6,
                    Title = "Design Systems Masterclass",
                    Description = "Build and scale design systems.",
                    Price = 99.99m,
                    Level = CourseLevel.Advanced,
                    IsPublished = false,
                    PublishedDate = null,        // not published yet
                    InstructorId = 3,
                    CategoryId = 4
                });
        }
    }
}