using GymDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymDemo.Data.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");

        builder.Property(m => m.FullName).IsRequired().HasMaxLength(100);
        builder.Property(m => m.Phone).IsRequired().HasMaxLength(20);
        builder.Property(m => m.Email).HasMaxLength(150);
        builder.HasIndex(m => m.Phone).IsUnique();

        builder.HasData(
            new Member { Id = 1, FullName = "Omar Hassan", Phone = "01012345678", Email = "omar@example.com",  JoinedAt = new DateTime(2026, 9, 1) },
            new Member { Id = 2, FullName = "Salma Adel",  Phone = "01198765432", Email = "salma@example.com", JoinedAt = new DateTime(2026, 10, 5) });
    }
}
