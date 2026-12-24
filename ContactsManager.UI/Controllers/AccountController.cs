using ContactsManager.Core.DTO.PersonDTO;
using Microsoft.AspNetCore.Mvc;

namespace contacts;

[Route("[controller]/[action]")]
public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(RegisterDTO registerDto)
    {
        return RedirectToAction(nameof(HomeController.Index), "Home");
    }
}