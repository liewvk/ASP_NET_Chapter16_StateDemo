using Microsoft.AspNetCore.Mvc;
using StateDemo.Models;
using System.Text.Json;

namespace StateDemo.Controllers;

public class CartController : Controller
{
    private const string CartKey = "ShoppingCart";
    private static readonly List<Product> Catalogue = new()
    {
        new Product(1, "C# Handbook", 45.00m),
        new Product(2, "Web Development Guide", 60.00m),
        new Product(3, "Programming Notebook", 12.00m)
    };

    private Dictionary<int, int> ReadCart()
    {
        string? json = HttpContext.Session.GetString(CartKey);
        if (string.IsNullOrEmpty(json))
            return new Dictionary<int, int>();

        try
        {
            return JsonSerializer.Deserialize<
                Dictionary<int, int>>(json) ?? new();
        }
        catch (JsonException)
        {
            HttpContext.Session.Remove(CartKey);
            return new Dictionary<int, int>();
        }
    }

    private void WriteCart(Dictionary<int, int> cart)
    {
        HttpContext.Session.SetString(CartKey,
            JsonSerializer.Serialize(cart));
    }

    public IActionResult Index()
    {
        var cart = ReadCart();
        var lines = Catalogue
            .Where(p => cart.ContainsKey(p.Id)
                && cart[p.Id] > 0)
            .Select(p => new CartLine(p, cart[p.Id]))
            .ToList();

        var model = new CartPageModel
        {
            Products = Catalogue.ToList(),
            Lines = lines
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(int id)
    {
        if (!ModelState.IsValid ||
            !Catalogue.Any(p => p.Id == id))
            return BadRequest("Invalid product.");

        var cart = ReadCart();
        int quantity = cart.GetValueOrDefault(id);
        if (quantity >= 99)
        {
            TempData["Message"] = "Quantity limit reached.";
        }
        else
        {
            cart[id] = quantity + 1;
            WriteCart(cart);
            TempData["Message"] = "Product added.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        if (!ModelState.IsValid ||
            !Catalogue.Any(p => p.Id == id))
            return BadRequest("Invalid product.");

        var cart = ReadCart();
        if (cart.TryGetValue(id, out int quantity))
        {
            if (quantity <= 1)
                cart.Remove(id);
            else
                cart[id] = quantity - 1;
            WriteCart(cart);
            TempData["Message"] = "One unit removed.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        HttpContext.Session.Remove(CartKey);
        TempData["Message"] = "Cart cleared.";
        return RedirectToAction(nameof(Index));
    }
}
