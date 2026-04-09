using Food_Cycling.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Food_Cycling.Controllers;

public class AccountController : Controller
{
    public IActionResult Login() => View(UiPageFactory.LoginPage());

    public IActionResult Register() => View(UiPageFactory.RegisterPage());
}
