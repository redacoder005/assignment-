using LearningPlatform.Data;
using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

internal static partial class Program
{
    
    static void Unenroll(int studentId, int courseId)
    {
        Console.WriteLine($"\n--- Unenroll student {studentId} from course {courseId} ---");

        using var context = new LearningContext();

        var enrollment = context.Enrollments.Find(studentId, courseId);
        if (enrollment == null)
        {
            Console.WriteLine("Enrollment not found.");
            return;
        }

        context.Enrollments.Remove(enrollment);   
        context.SaveChanges();                    

        Console.WriteLine("Enrollment deleted.");
    }

    
    static int AddCategory(string name, int? parentId)
    {
        using var context = new LearningContext();

        var category = new Category { Name = name, ParentCategoryId = parentId };
        context.Categories.Add(category);
        context.SaveChanges();

        Console.WriteLine($"\nCategory \"{name}\" added (Id = {category.Id}).");
        return category.Id;
    }

    
    static void DeleteCategoryUnsafe(int categoryId)
    {
        Console.WriteLine($"\n--- Delete category {categoryId} (unsafe version) ---");

        using var context = new LearningContext();

        var category = context.Categories.Find(categoryId);
        if (category == null)
        {
            Console.WriteLine($"Category {categoryId} not found.");
            return;
        }

        try
        {
            context.Categories.Remove(category);
            context.SaveChanges();
            Console.WriteLine($"Category \"{category.Name}\" deleted.");
        }
        catch (DbUpdateException ex)
        {
    
            Console.WriteLine("DbUpdateException caught!");
            Console.WriteLine($"Message: {ex.Message}");
            Console.WriteLine($"Inner message: {ex.InnerException?.Message}");
        }
    }

    static void DeleteCategorySafe(int categoryId)
    {
        Console.WriteLine($"\n--- Delete category {categoryId} (safe version) ---");

        using var context = new LearningContext();

        var category = context.Categories.Find(categoryId);
        if (category == null)
        {
            Console.WriteLine($"Category {categoryId} not found.");
            return;
        }

        if (context.Categories.Any(c => c.ParentCategoryId == categoryId))
        {
            Console.WriteLine($"Refused: \"{category.Name}\" still has sub-categories.");
            return;
        }

        
        if (context.Courses.Any(c => c.CategoryId == categoryId))
        {
            Console.WriteLine($"Refused: \"{category.Name}\" still has courses.");
            return;
        }

        context.Categories.Remove(category);
        context.SaveChanges();

        Console.WriteLine($"Category \"{category.Name}\" deleted.");
    }

    
    static void DeleteCourse(int courseId)
    {
        Console.WriteLine($"\n--- Delete course {courseId} ---");

        using var context = new LearningContext();

        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

        int before = context.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"Enrollments of \"{course.Title}\" before the delete: {before}");

        context.Courses.Remove(course);
        context.SaveChanges();

        int after = context.Enrollments.Count(e => e.CourseId == courseId);
        Console.WriteLine($"Enrollments of \"{course.Title}\" after the delete: {after}");

        
    }
}