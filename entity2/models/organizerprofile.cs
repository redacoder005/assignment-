namespace EventHub.Models
{
    public class OrganizerProfile
    {
        public int Id { get; set; }
        public string? Biography { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? LogoUrl { get; set; }

        // FK + navigation (this is the dependent side)
        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; } = null!;
    }
}