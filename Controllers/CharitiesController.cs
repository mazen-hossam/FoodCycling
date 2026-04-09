using Food_Cycling.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Food_Cycling.Controllers;

public class CharitiesController : Controller
{
    public IActionResult Index() => View(UiPageFactory.CharitiesList());

    public IActionResult Details(int id) => View(UiPageFactory.CharityDetails(id));

    public IActionResult Create() => View("Edit", UiPageFactory.CharityForm("Create Charity"));

    public IActionResult Edit(int id) => View(UiPageFactory.CharityForm($"Edit Charity #{id}"));
}
