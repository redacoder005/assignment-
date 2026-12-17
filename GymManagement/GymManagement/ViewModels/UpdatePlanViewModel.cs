using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels;


public class UpdatePlanViewModel
{
    
    public string? PlanName { get; set; }

    [Required(ErrorMessage = "Description is required")]
    [StringLength(500, ErrorMessage = "Description can't be longer than 500 characters")]
    public string Description { get; set; } = string.Empty;

    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
    public int DurationDays { get; set; }

    [Range(1, 100000, ErrorMessage = "Price must be between 1 and 100,000")]
    public decimal Price { get; set; }
}
