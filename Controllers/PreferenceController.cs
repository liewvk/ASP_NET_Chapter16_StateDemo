using Microsoft.AspNetCore.Mvc;

namespace StateDemo.Controllers;

public class PreferenceController : Controller
{
    private const string Key = "demo-theme";

    public IActionResult Index()
    {
        string? theme = Request.Cookies[Key];
        return View("Index", theme == "dark"
            ? (object)"dark" : (object)"light");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Save(string theme)
    {
        if (theme is not ("light" or "dark"))
            return BadRequest("Unknown theme.");

        Response.Cookies.Append(Key, theme,
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            });
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reset()
    {
        Response.Cookies.Delete(Key,
            new CookieOptions { Path = "/" });
        return RedirectToAction(nameof(Index));
    }
}
