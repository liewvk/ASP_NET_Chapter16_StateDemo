using Microsoft.AspNetCore.Mvc;

namespace StateDemo.Controllers;

public class CounterController : Controller
{
    private const string Key = "VisitCounter";

    public IActionResult Index()
    {
        int count = HttpContext.Session.GetInt32(Key) ?? 0;
        return View(count);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Increment()
    {
        int count = HttpContext.Session.GetInt32(Key) ?? 0;
        HttpContext.Session.SetInt32(Key, count + 1);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reset()
    {
        HttpContext.Session.Remove(Key);
        return RedirectToAction(nameof(Index));
    }
}

