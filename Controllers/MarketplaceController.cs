using Food_Cycling.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Food_Cycling.Controllers;

public class MarketplaceController : Controller
{
    public IActionResult Index() => View(UiPageFactory.PublicHome());

    public IActionResult Offers() => View(UiPageFactory.PublicOffers());

    [Route("Marketplace/Offers/{id:int}")]
    public IActionResult OfferDetails(int id) => View(UiPageFactory.PublicOfferDetails(id));

    public IActionResult MyOrders() => View(UiPageFactory.UserOrders());
}
