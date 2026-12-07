namespace GymDemo.ViewModels;


public class PersonInput
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }

    
    public List<string> Interests { get; set; } = new();
}
