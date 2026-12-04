using LearningPlatform.Data;
using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

internal static partial class Program
{
 
    static void ChangePrice(int courseId, decimal newPrice)
    {
        Console.WriteLine($"\n--- Change the price of course {courseId} to {newPrice} ---");

        if (newPrice <= 0)
        {
            Console.WriteLine("Refused: the price must be greater than 0.");
            return;
        }

        using var context = new LearningContext();

        var course = context.Courses.Find(courseId);   
        if (course == null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

        decimal oldPrice = course.Price;
        course.Price = newPrice;                       
        context.SaveChanges();                         

        Console.WriteLine($"\"{course.Title}\": price changed from {oldPrice} to {course.Price}.");
    }

    
    static void UpdateProgress(int studentId, int courseId, int newProgress)
    {
        Console.WriteLine($"\n--- Update progress of student {studentId} in course {courseId} to {newProgress}% ---");

        if (newProgress < 0 || newProgress > 100)
        {
            Console.WriteLine("Refused: the progress must be between 0 and 100.");
            return;
        }

        using var context = new LearningContext();

       
        var enrollment = context.Enrollments.Find(studentId, courseId);
        if (enrollment == null)
        {
            Console.WriteLine("Enrollment not found.");
            return;
        }

        enrollment.Progress = newProgress;

        if (newProgress == 100)
            enrollment.Status = EnrollmentStatus.Completed;   // 100% means Completed

        context.SaveChanges();

        Console.WriteLine($"Progress is now {enrollment.Progress}% | Status: {enrollment.Status}");
    }

    
    static void PublishCourse(int courseId)
    {
        Console.WriteLine($"\n--- Publish course {courseId} ---");

        using var context = new LearningContext();

        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Course {courseId} not found.");
            return;
        }

        if (course.IsPublished)
        {
            Console.WriteLine($"\"{course.Title}\" is already published.");
            return;
        }

        course.IsPublished = true;
        course.PublishedDate = DateTime.Now;           // recorded only when the course gets published
        context.SaveChanges();

        Console.WriteLine($"\"{course.Title}\" is now published on {course.PublishedDate:yyyy-MM-dd}.");
    }
}