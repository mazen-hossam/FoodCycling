using Food_Cycling.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Food_Cycling.Controllers;

public class RecyclingController : Controller
{
    public IActionResult Index() => RedirectToAction(nameof(Requests));

    public IActionResult Companies() => View(UiPageFactory.RecyclingCompaniesList());

    public IActionResult Requests() => View(UiPageFactory.RecyclingRequestsList());

    public IActionResult Details(int id) => View(UiPageFactory.RecyclingRequestDetails(id));

    public IActionResult CreateRequest() => View(UiPageFactory.RecyclingRequestForm());
}
