using GymDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymDemo.Data.Configurations;

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.ToTable("Memberships");

        // Relationship: Member 1 ──── * Membership
        builder.HasOne(ms => ms.Member)
               .WithMany(m => m.Memberships)
               .HasForeignKey(ms => ms.MemberId)
               .OnDelete(DeleteBehavior.Restrict);

        // Relationship: Plan 1 ──── * Membership
        builder.HasOne(ms => ms.Plan)
               .WithMany(p => p.Memberships)
               .HasForeignKey(ms => ms.PlanId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Membership { Id = 1, MemberId = 1, PlanId = 2, StartDate = new DateTime(2026, 11, 1),  EndDate = new DateTime(2027, 1, 30) },
            new Membership { Id = 2, MemberId = 2, PlanId = 1, StartDate = new DateTime(2026, 11, 10), EndDate = new DateTime(2026, 12, 10) });
    }
}
