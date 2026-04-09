using Food_Cycling.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Food_Cycling.Controllers;

public class DonationsController : Controller
{
    public IActionResult Index() => View(UiPageFactory.DonationsList());

    public IActionResult Details(int id) => View(UiPageFactory.DonationDetails(id));

    public IActionResult Create() => View(UiPageFactory.DonationForm());
}
