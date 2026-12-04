using LearningPlatform.Data;
using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

internal static partial class Program
{
   
    static void FindCourse(int id, string title)
    {
        Console.WriteLine($"\n--- Find a course (Id = {id}, title = \"{title}\") ---");

        using var context = new LearningContext();

        
        var byId = context.Courses.Find(id);
        if (byId == null)
            Console.WriteLine($"By Id: course {id} not found.");
        else
            Console.WriteLine($"By Id: {byId.Title} | {byId.Level} | {byId.Price}");

        
        var byTitle = context.Courses.FirstOrDefault(c => c.Title == title);
        if (byTitle == null)
            Console.WriteLine($"By title: \"{title}\" not found.");
        else
            Console.WriteLine($"By title: {byTitle.Title} (Id = {byTitle.Id}) | {byTitle.Level} | {byTitle.Price}");
    }

    static void FilterCoursesByPrice(decimal min, decimal max)
    {
        Console.WriteLine($"\n--- Courses priced between {min} and {max} (highest first) ---");

        if (min > max)
        {
            Console.WriteLine("Refused: the minimum price cannot be greater than the maximum price.");
            return;
        }

        using var context = new LearningContext();

        var courses = context.Courses
            .AsNoTracking()                                  // read-only, so no tracking needed
            .Where(c => c.Price >= min && c.Price <= max)
            .OrderByDescending(c => c.Price)
            .Select(c => new { c.Title, c.Level, c.Price })  // only the title, level and price
            .ToList();

        if (courses.Count == 0)
        {
            Console.WriteLine("No courses found in this price range.");
            return;
        }

        foreach (var c in courses)
            Console.WriteLine($"{c.Title} | {c.Level} | {c.Price}");
    }

    static void PrintSubCategories(int categoryId)
    {
        Console.WriteLine($"\n--- Sub-categories of category {categoryId} ---");

        using var context = new LearningContext();

        var parent = context.Categories.Find(categoryId);
        if (parent == null)
        {
            Console.WriteLine($"Category {categoryId} not found.");
        }
        else
        {
       
            var subs = context.Categories
                .AsNoTracking()
                .Where(c => c.ParentCategoryId == categoryId)
                .ToList();

            Console.WriteLine($"Direct sub-categories of \"{parent.Name}\":");
            if (subs.Count == 0)
                Console.WriteLine("  (none)");
            foreach (var s in subs)
                Console.WriteLine($"  - {s.Name} (Id = {s.Id})");
        }

 
        var topLevel = context.Categories
            .AsNoTracking()
            .Where(c => c.ParentCategoryId == null)
            .ToList();

        Console.WriteLine("Top-level categories:");
        foreach (var t in topLevel)
            Console.WriteLine($"  - {t.Name} (Id = {t.Id})");
    }

 
    static void PrintCourseRoster(int courseId)
    {
        Console.WriteLine($"\n--- Roster of course {courseId} ---");

        using var context = new LearningContext();

        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

   
        var studentIds = context.Enrollments
            .AsNoTracking()
            .Where(e => e.CourseId == courseId)
            .Select(e => e.StudentId)
            .ToList();

        Console.WriteLine($"\"{course.Title}\" has {studentIds.Count} enrolled student(s).");

     
        var students = context.Students
            .AsNoTracking()
            .Where(s => studentIds.Contains(s.Id))
            .ToList();

        foreach (var s in students)
            Console.WriteLine($"  - {s.FullName}");
    }
}