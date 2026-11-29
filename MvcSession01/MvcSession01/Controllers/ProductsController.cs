using Microsoft.AspNetCore.Mvc;
using Route.MvcSession01.Models;
using Route.MvcSession01.Services;

namespace Route.MvcSession01.Controllers;

// Convention: name ends with "Controller", inherits Controller,
// views live in Views/Products/, view file = action name.
public class ProductsController : Controller
{
    private readonly ProductStore _store;

    public ProductsController(ProductStore store) => _store = store;

    // GET /Products
    public IActionResult Index() => View(_store.GetAll());

    // GET /Products/Details/2   (also /shop/2 through the "shop" route)
    public IActionResult Details(int id)
    {
        var product = _store.GetById(id);

        if (product is null)
            return NotFound();      // 404

        return View(product);       // 200 + HTML
    }

    // GET /Products/Create  -> Views/Products/Create.cshtml (the Save button of Quick Check Q3)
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
