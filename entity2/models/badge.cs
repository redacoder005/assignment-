namespace EventHub.Models
{
    public enum BadgeTier
    {
        Standard,
        VIP
    }

    public class Badge
    {
        public int Id { get; set; }
        public int BadgeNumber { get; set; }
        public DateTime IssuedDate { get; set; }
        public BadgeTier Tier { get; set; }

        // FK + navigation (this is the dependent side)
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; } = null!;
    }
}