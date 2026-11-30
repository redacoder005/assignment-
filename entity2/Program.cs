using EventHub.Data;
using EventHub.Models;
using Microsoft.EntityFrameworkCore;

using var context = new EventHubContext();

Console.WriteLine(context.Database.CanConnect()
    ? "Connected to EventHubDb successfully!"
    : "Cannot connect to the database.");


if (!context.Organizers.Any())
{
    var organizer = new Organizer
    {
        Name = "Sara Mohamed",
        CompanyName = "TechEvents Co",
        IsVerified = true,
        Profile = new OrganizerProfile                      
        {
            Biography = "We organize technology events.",
            WebsiteUrl = "https://techevents.example.com",
            LogoUrl = "logo.png"
        },
        Events = new List<Event>                            
        {
            new Event
            {
                Title = "C# Workshop",
                Description = "A hands-on workshop about C# and .NET.",
                StartDate = new DateTime(2027, 1, 15, 10, 0, 0),
                EndDate = new DateTime(2027, 1, 15, 16, 0, 0),
                MaxAttendees = 50
            },
            new Event
            {
                Title = "EF Core Meetup",
                Description = "An evening meetup about Entity Framework Core.",
                StartDate = new DateTime(2027, 2, 10, 18, 0, 0),
                MaxAttendees = 100                         
            }
        }
    };

    var attendee = new Attendee
    {
        FullName = "Omar Hassan",
        Email = "omar@email.com",
        Street = "12 Nile Street",
        City = "Giza",
        Country = "Egypt",
        PostalCode = "12511",
        Badge = new Badge                                   
        {
            BadgeNumber = 1001,
            Tier = BadgeTier.VIP
            
        }
    };

    context.Organizers.Add(organizer);
    context.Attendees.Add(attendee);
    context.SaveChanges();
    Console.WriteLine("Sample data saved.");
}


Console.WriteLine();
foreach (var o in context.Organizers.Include(o => o.Profile).Include(o => o.Events))
{
    Console.WriteLine($"Organizer: {o.Name} ({o.CompanyName}) | Verified: {o.IsVerified}");
    Console.WriteLine($"  Profile: {o.Profile?.Biography} | {o.Profile?.WebsiteUrl}");
    foreach (var e in o.Events)
        Console.WriteLine($"  Event: {e.Title} | Starts: {e.StartDate} | Max: {e.MaxAttendees}");
}

Console.WriteLine();
foreach (var a in context.Attendees.Include(a => a.Badge))
{
    Console.WriteLine($"Attendee: {a.FullName} | {a.Email}");
    Console.WriteLine($"  Address: {a.FullAddress}");
    Console.WriteLine($"  Badge #{a.Badge?.BadgeNumber} | Tier: {a.Badge?.Tier} | Issued: {a.Badge?.IssuedDate}");
}