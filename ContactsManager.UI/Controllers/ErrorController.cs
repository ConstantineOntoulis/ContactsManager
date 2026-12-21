using Microsoft.AspNetCore.Mvc;

namespace contacts;

public class ErrorController : Controller
{
    [Route("/Error")]
    public IActionResult Error()
    {
        ViewBag.ErrorMessage = "An unexpected error occurred.";

        return View();
    }
}