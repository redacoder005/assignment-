namespace GymDemo.ViewModels;

public record BindingRow(string Source, string Name, string Value);

public class BindingResultViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Request { get; set; } = string.Empty;
    public List<BindingRow> Rows { get; set; } = new();
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
}
