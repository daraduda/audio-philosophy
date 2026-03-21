using Microsoft.AspNetCore.Mvc;

namespace SoundSystem.Controllers
{
    public class ItemsController : BaseController
    {
        public IActionResult List(int id, string slug)
        {
            ViewBag.Title = "Products List";
            int.TryParse(RouteData.Values["id"]?.ToString(), out id);
            ViewBag.CategoryId = id;
            return View();
        }

        public IActionResult Views(int id, string slug)
        {
            ViewBag.Title = "Products Views";
            int.TryParse(RouteData.Values["id"]?.ToString(), out id);
            ViewBag.ItemsId = id;
            return View();
        }
    }
}
