using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels;

// ViewModel = the shape of the SCREEN (not of the table).
// It has ONLY what the form needs, so a hacker can't "overpost" Name, IsActive, CreatedAt...
public class UpdatePlanViewModel
{
    // Display only (the input is readonly) - it is NOT copied back to the entity.
    public string? PlanName { get; set; }

    [Required(ErrorMessage = "Description is required")]
    [StringLength(500, ErrorMessage = "Description can't be longer than 500 characters")]
    public string Description { get; set; } = string.Empty;

    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
    public int DurationDays { get; set; }

    [Range(1, 100000, ErrorMessage = "Price must be between 1 and 100,000")]
    public decimal Price { get; set; }
}
