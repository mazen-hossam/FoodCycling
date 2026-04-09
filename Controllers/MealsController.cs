using Food_Cycling.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Food_Cycling.Controllers;

public class MealsController : Controller
{
    public IActionResult Index() => View(UiPageFactory.MealsList());

    public IActionResult Details(int id) => View(UiPageFactory.MealDetails(id));

    public IActionResult Create() => View("Edit", UiPageFactory.MealForm("Create Meal"));

    public IActionResult Edit(int id) => View(UiPageFactory.MealForm($"Edit Meal #{id}"));
}
