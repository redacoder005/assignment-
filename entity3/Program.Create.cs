using LearningPlatform.Data;
using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

internal static partial class Program
{
 
    static int AddInstructor(string fullName, string email, string? bio)
    {
        Console.WriteLine("\n--- Add an instructor ---");

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("Refused: the full name and the email are required.");
            return 0;
        }

        using var context = new LearningContext();

        var instructor = new Instructor
        {
            FullName = fullName,
            Email = email,
            Bio = bio,
            JoinedDate = DateTime.Today
        };

        context.Instructors.Add(instructor);   
        context.SaveChanges();                 

        Console.WriteLine($"Instructor added. Generated Id = {instructor.Id}");
        return instructor.Id;
    }

  
    static int AddCourse(string title, decimal price, CourseLevel level, int instructorId, int categoryId)
    {
        Console.WriteLine($"\n--- Add a course: {title} ---");

        if (string.IsNullOrWhiteSpace(title) || price <= 0)
        {
            Console.WriteLine("Refused: the title is required and the price must be greater than 0.");
            return 0;
        }

        using var context = new LearningContext();

        
        if (!context.Instructors.Any(i => i.Id == instructorId))
        {
            Console.WriteLine($"Refused: instructor {instructorId} does not exist.");
            return 0;
        }

        if (!context.Categories.Any(c => c.Id == categoryId))
        {
            Console.WriteLine($"Refused: category {categoryId} does not exist.");
            return 0;
        }

        var course = new Course
        {
            Title = title,
            Price = price,
            Level = level,
            IsPublished = false,          
            PublishedDate = null,         
            InstructorId = instructorId,  
            CategoryId = categoryId
        };

        context.Courses.Add(course);
        context.SaveChanges();

        Console.WriteLine($"Course added. Generated Id = {course.Id}");
        return course.Id;
    }

   
    static List<int> AddSeveralStudents()
    {
        Console.WriteLine("\n--- Add several students ---");

        using var context = new LearningContext();

        var students = new List<Student>
        {
            new Student { FullName = "Sara Ahmed",   Email = "sara.ahmed@mail.com",   DateOfBirth = new DateTime(2000, 4, 10) },
            new Student { FullName = "Mazen Wael",   Email = "mazen.wael@mail.com",   DateOfBirth = new DateTime(1999, 8, 22) },
            new Student { FullName = "Salma Yasser", Email = "salma.yasser@mail.com", DateOfBirth = new DateTime(2003, 12, 5) }
        };

        context.Students.AddRange(students);   // one AddRange
        context.SaveChanges();                 // one SaveChanges

        foreach (var s in students)
            Console.WriteLine($"Student added: {s.FullName} (Id = {s.Id})");

        return students.Select(s => s.Id).ToList();
    }

    
    static void EnrollStudent(int studentId, int courseId)
    {
        Console.WriteLine($"\n--- Enroll student {studentId} in course {courseId} ---");

        using var context = new LearningContext();

        var student = context.Students.Find(studentId);
        if (student == null)
        {
            Console.WriteLine($"Refused: student {studentId} does not exist.");
            return;
        }

        var course = context.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine($"Refused: course {courseId} does not exist.");
            return;
        }

        if (!course.IsPublished)
        {
            Console.WriteLine($"Refused: course \"{course.Title}\" is not published yet.");
            return;
        }

        // Find with the composite key (StudentId, CourseId)
        if (context.Enrollments.Find(studentId, courseId) != null)
        {
            Console.WriteLine($"Refused: {student.FullName} is already enrolled in \"{course.Title}\".");
            return;
        }

        context.Enrollments.Add(new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrolledDate = DateTime.Today,
            Progress = 0,
            Status = EnrollmentStatus.Active
        });
        context.SaveChanges();

        Console.WriteLine($"Done: {student.FullName} is now enrolled in \"{course.Title}\".");
    }
}