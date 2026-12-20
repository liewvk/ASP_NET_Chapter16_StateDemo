using Microsoft.AspNetCore.Mvc;

namespace StateDemo.Controllers;

public class BrowseController : Controller
{
    public IActionResult Index(
        string category = "All", int page = 1)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid filter.");

        if (category is not ("All" or "Books" or "Courses"))
            category = "All";

        ViewData["Category"] = category;
        ViewData["Page"] = Math.Clamp(page, 1, 5);
        return View();
    }
}
