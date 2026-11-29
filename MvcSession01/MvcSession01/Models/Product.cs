namespace Route.MvcSession01.Models;

// M = Model: the data and its rules
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
