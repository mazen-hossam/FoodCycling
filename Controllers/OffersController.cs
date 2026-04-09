using Food_Cycling.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Food_Cycling.Controllers;

public class OffersController : Controller
{
    public IActionResult Index() => View(UiPageFactory.OffersList());

    public IActionResult Details(int id) => View(UiPageFactory.OfferDetails(id));

    public IActionResult Create() => View("Edit", UiPageFactory.OfferForm("Create Offer"));

    public IActionResult Edit(int id) => View(UiPageFactory.OfferForm($"Edit Offer #{id}"));

    public IActionResult AssignMeals(int id) => View(UiPageFactory.OfferMealAssignment(id));
}
