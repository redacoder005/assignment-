using LearningPlatform.Data;
using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

internal static partial class Program
{
    static void Main()
    {
        SeedStudentsAndEnrollments();

        
        Console.WriteLine("\n==================== CREATE ====================");

        int instructorId = AddInstructor("Sara Fouad", "sara.fouad@learn.com", "Cloud and DevOps trainer.");
        AddInstructor("", "bad@learn.com", null);                                       

        int newCourseId = AddCourse("Docker for Beginners", 59.99m, CourseLevel.Beginner, instructorId, 2);
        AddCourse("Ghost Course", 10m, CourseLevel.Beginner, 999, 2);                   
        AddCourse("Ghost Course", 10m, CourseLevel.Beginner, instructorId, 999);        

        var newStudentIds = AddSeveralStudents();

        EnrollStudent(newStudentIds[0], 1);           
        EnrollStudent(newStudentIds[0], 1);         
        EnrollStudent(newStudentIds[1], 4);           
        EnrollStudent(newStudentIds[1], newCourseId); 
        EnrollStudent(999, 1);                        
        EnrollStudent(newStudentIds[1], 999);         

        
        Console.WriteLine("\n==================== READ ====================");

        FindCourse(2, "Advanced EF Core");
        FindCourse(999, "Not A Real Course");         

        FilterCoursesByPrice(50m, 100m);
        FilterCoursesByPrice(100m, 50m);              

        PrintSubCategories(1);                        
        PrintSubCategories(999);                      

        PrintCourseRoster(1);
        PrintCourseRoster(999);                       

        
        Console.WriteLine("\n==================== UPDATE ====================");

        ChangePrice(1, 54.99m);
        ChangePrice(999, 10m);                        
        ChangePrice(1, -5m);                         

        UpdateProgress(1, 2, 70);                     
        UpdateProgress(3, 5, 100);                   
        UpdateProgress(1, 2, 150);                    
        UpdateProgress(999, 1, 50);                   

        PublishCourse(newCourseId);                   
        PublishCourse(newCourseId);                   
        PublishCourse(999);

      
        Console.WriteLine("\n==================== DELETE ====================");

        
        Unenroll(newStudentIds[0], 1);                
        Unenroll(newStudentIds[0], 1);              
        Unenroll(999, 1);                             

 
        DeleteCategoryUnsafe(1);                      
        DeleteCategorySafe(1);                        
        int tempCategoryId = AddCategory("Temporary Category", null);
        DeleteCategorySafe(tempCategoryId);           
        DeleteCategorySafe(999);                      

        
        int tempCourseId = AddCourse("Temporary Course", 20m, CourseLevel.Beginner, instructorId, 2);
        PublishCourse(tempCourseId);
        EnrollStudent(newStudentIds[0], tempCourseId);
        EnrollStudent(newStudentIds[1], tempCourseId);
        DeleteCourse(tempCourseId);
        DeleteCourse(999);                            
    }


    static void SeedStudentsAndEnrollments()
    {
        using var context = new LearningContext();
        context.Database.Migrate();                 

        if (!context.Students.Any())
        {
            context.Students.AddRange(
                new Student { FullName = "Omar Hassan", Email = "omar.hassan@mail.com", DateOfBirth = new DateTime(2000, 3, 12) },
                new Student { FullName = "Laila Mostafa", Email = "laila.mostafa@mail.com", DateOfBirth = new DateTime(1999, 7, 25) },
                new Student { FullName = "Youssef Adel", Email = "youssef.adel@mail.com", DateOfBirth = new DateTime(2001, 11, 2) },
                new Student { FullName = "Nour Ibrahim", Email = "nour.ibrahim@mail.com", DateOfBirth = new DateTime(1998, 1, 30) },
                new Student { FullName = "Hana Tarek", Email = "hana.tarek@mail.com", DateOfBirth = new DateTime(2002, 9, 18) });
            context.SaveChanges();
            Console.WriteLine("5 students seeded.");
        }

        if (!context.Enrollments.Any())
        {
            var students = context.Students.OrderBy(s => s.Id).Take(5).ToList();
            if (students.Count < 5)
            {
                Console.WriteLine("Not enough students to seed enrollments.");
                return;
            }

    
            context.Enrollments.AddRange(
                new Enrollment { StudentId = students[0].Id, CourseId = 1, EnrolledDate = new DateTime(2026, 5, 1), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 92.5m },
                new Enrollment { StudentId = students[0].Id, CourseId = 2, EnrolledDate = new DateTime(2026, 5, 10), Progress = 45, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = students[1].Id, CourseId = 1, EnrolledDate = new DateTime(2026, 5, 3), Progress = 30, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = students[1].Id, CourseId = 3, EnrolledDate = new DateTime(2026, 5, 12), Progress = 10, Status = EnrollmentStatus.Dropped },
                new Enrollment { StudentId = students[2].Id, CourseId = 2, EnrolledDate = new DateTime(2026, 5, 5), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 88m },
                new Enrollment { StudentId = students[2].Id, CourseId = 5, EnrolledDate = new DateTime(2026, 5, 15), Progress = 60, Status = EnrollmentStatus.Active },
                new Enrollment { StudentId = students[3].Id, CourseId = 1, EnrolledDate = new DateTime(2026, 5, 7), Progress = 5, Status = EnrollmentStatus.Dropped },
                new Enrollment { StudentId = students[4].Id, CourseId = 3, EnrolledDate = new DateTime(2026, 5, 20), Progress = 20, Status = EnrollmentStatus.Active });
            context.SaveChanges();
            Console.WriteLine("8 enrollments seeded.");
        }
    }
}