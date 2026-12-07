namespace GymDemo.Models;

public class Member
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime JoinedAt { get; set; }

    
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}
