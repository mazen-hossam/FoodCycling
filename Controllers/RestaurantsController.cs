using Food_Cycling.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Food_Cycling.Controllers;

public class RestaurantsController : Controller
{
    public IActionResult Index() => View(UiPageFactory.RestaurantsList());

    public IActionResult Details(int id) => View(UiPageFactory.RestaurantDetails(id));

    public IActionResult Create() => View("Edit", UiPageFactory.RestaurantForm("Create Restaurant"));

    public IActionResult Edit(int id) => View(UiPageFactory.RestaurantForm($"Edit Restaurant #{id}"));

    public IActionResult Documents(int id) => View(UiPageFactory.RestaurantDocuments(id));
}
