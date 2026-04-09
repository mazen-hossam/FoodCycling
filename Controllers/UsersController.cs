using Food_Cycling.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Food_Cycling.Controllers;

public class UsersController : Controller
{
    public IActionResult Index() => View(UiPageFactory.UsersList());

    public IActionResult Details(int id) => View(UiPageFactory.UserDetails(id));
}
