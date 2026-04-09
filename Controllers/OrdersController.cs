using Food_Cycling.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Food_Cycling.Controllers;

public class OrdersController : Controller
{
    public IActionResult Index() => View(UiPageFactory.OrdersList());

    public IActionResult Details(int id) => View(UiPageFactory.OrderDetails(id));
}
