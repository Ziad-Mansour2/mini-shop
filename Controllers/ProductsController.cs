using Microsoft.AspNetCore.Mvc;
using MiniShop.Models;

namespace MiniShop.Controllers;

public class ProductsController : Controller
{
    private static readonly List<Product> _products = new()
    {
        new Product
        {
            Id = 1,
            Name = "Laptop",
            Price = 25000,
            Category = "Electronics",
            Description = "High-performance laptop suitable for programming, multitasking, and everyday work."
        },
        new Product
        {
            Id = 2,
            Name = "Mouse",
            Price = 350,
            Category = "Electronics",
            Description = "Comfortable wireless optical mouse with long battery life."
        },
        new Product
        {
            Id = 3,
            Name = "Desk Lamp",
            Price = 600,
            Category = "Home",
            Description = "Adjustable LED desk lamp with warm and cool lighting modes."
        },
        new Product
        {
            Id = 4,
            Name = "Notebook",
            Price = 120,
            Category = "Stationery",
            Description = "Hardcover lined notebook with 200 thick pages."
        },
        new Product
        {
            Id = 5,
            Name = "Coffee Mug",
            Price = 180,
            Category = "Home",
            Description = "Minimalist ceramic coffee mug (350ml), dishwasher safe."
        }
    };

    // GET: /Products?search=...&category=...
    public IActionResult Index(string? search, string? category)
    {
        var query = _products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        ViewBag.Search = search;
        ViewBag.SelectedCategory = category;

        return View(query.ToList());
    }

    // GET: /Products/Details/1
    public IActionResult Details(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null)
            return NotFound();

        return View(product);
    }
}