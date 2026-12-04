namespace LearningPlatform.Models
{
    public class Enrollment
    {
        // Composite key: (StudentId, CourseId), configured in the next step
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        // Data that belongs to the link itself
        public DateTime EnrolledDate { get; set; }
        public int Progress { get; set; }                // 0 to 100
        public EnrollmentStatus Status { get; set; }
        public decimal? FinalGrade { get; set; }         // optional, only when completed
    }
}