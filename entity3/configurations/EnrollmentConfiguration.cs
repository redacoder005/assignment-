using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LearningPlatform.Configurations
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            // Composite key: a student can enroll in the same course only once
            builder.HasKey(e => new { e.StudentId, e.CourseId });

            builder.Property(e => e.EnrolledDate).IsRequired();
            builder.Property(e => e.Progress).IsRequired();
            builder.Property(e => e.Status).IsRequired();
            builder.Property(e => e.FinalGrade).HasPrecision(5, 2);  // optional

            // Student 1 ---- M Enrollment
            builder.HasOne(e => e.Student)
                   .WithMany(s => s.Enrollments)
                   .HasForeignKey(e => e.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Course 1 ---- M Enrollment
            // Cascade: deleting a course also deletes its enrollments
            builder.HasOne(e => e.Course)
                   .WithMany(c => c.Enrollments)
                   .HasForeignKey(e => e.CourseId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}