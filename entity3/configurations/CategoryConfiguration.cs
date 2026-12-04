using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LearningPlatform.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Description).HasMaxLength(300);  // optional

            // Self-reference: Category 1 ---- M SubCategories
            // Restrict = a parent that still has sub-categories cannot be deleted
            builder.HasOne(c => c.ParentCategory)
                   .WithMany(c => c.SubCategories)
                   .HasForeignKey(c => c.ParentCategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                // Level 1 (top-level, no parent)
                new Category { Id = 1, Name = "Programming", Description = "Software development courses", ParentCategoryId = null },
                new Category { Id = 4, Name = "Design", Description = "Design and creativity courses", ParentCategoryId = null },
                // Level 2
                new Category { Id = 2, Name = "Backend", Description = "Server-side development", ParentCategoryId = 1 },
                new Category { Id = 5, Name = "UI/UX", Description = "User interface and experience", ParentCategoryId = 4 },
                // Level 3
                new Category { Id = 3, Name = "ASP.NET", Description = "Web development with ASP.NET Core", ParentCategoryId = 2 });
        }
    }
}