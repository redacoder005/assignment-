using Route.MvcSession01.Models;

namespace Route.MvcSession01.Services;

// Tiny in-memory "store" standing in for the _store used in the slides.
public class ProductStore
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 25000m },
        new Product { Id = 2, Name = "Phone",  Price = 12000m },
        new Product { Id = 3, Name = "Mouse",  Price = 350m   },
    };

    public IEnumerable<Product> GetAll() => _products;

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public void Add(Product product)
    {
        product.Id = _products.Max(p => p.Id) + 1;
        _products.Add(product);
    }
}
