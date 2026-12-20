using Microsoft.AspNetCore.Mvc;

namespace StateDemo.Controllers;

public class NoticeController : Controller
{
    public IActionResult Index() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Save()
    {
        TempData["Message"] = "Demo operation completed.";
        return RedirectToAction(nameof(Index));
    }
}
