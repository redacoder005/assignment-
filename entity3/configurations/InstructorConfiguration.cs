using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LearningPlatform.Configurations
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.FullName).IsRequired().HasMaxLength(100);
            builder.Property(i => i.Email).IsRequired().HasMaxLength(200);
            builder.Property(i => i.Bio).HasMaxLength(500);          // optional
            builder.Property(i => i.JoinedDate).IsRequired();

            builder.HasData(
                new Instructor
                {
                    Id = 1,
                    FullName = "Ahmed Samir",
                    Email = "ahmed.samir@learn.com",
                    Bio = "Senior .NET developer and trainer.",
                    JoinedDate = new DateTime(2024, 1, 15)
                },
                new Instructor
                {
                    Id = 2,
                    FullName = "Mona Khaled",
                    Email = "mona.khaled@learn.com",
                    Bio = null,                                       // bio is optional
                    JoinedDate = new DateTime(2024, 6, 1)
                },
                new Instructor
                {
                    Id = 3,
                    FullName = "Karim Nabil",
                    Email = "karim.nabil@learn.com",
                    Bio = "UI/UX designer with 10 years of experience.",
                    JoinedDate = new DateTime(2025, 2, 20)
                });
        }
    }
}