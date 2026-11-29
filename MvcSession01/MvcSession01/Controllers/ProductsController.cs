using Microsoft.AspNetCore.Mvc;
using Route.MvcSession01.Models;
using Route.MvcSession01.Services;

namespace Route.MvcSession01.Controllers;


public class ProductsController : Controller
{
    private readonly ProductStore _store;

    public ProductsController(ProductStore store) => _store = store;

    
    public IActionResult Index() => View(_store.GetAll());

    
    public IActionResult Details(int id)
    {
        var product = _store.GetById(id);

        if (product is null)
            return NotFound();      

        return View(product);       
    }

    
    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Product product)
    {
        _store.Add(product);
        return RedirectToAction(nameof(Index)); // 302 -> new request to /Products
    }

    [NonAction]                     // NOT reachable by URL
    public void Helper() { }
}
