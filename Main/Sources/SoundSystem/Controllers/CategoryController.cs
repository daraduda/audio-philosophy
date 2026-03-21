using Microsoft.AspNetCore.Mvc;

namespace SoundSystem.Controllers
{
    public class CategoryController : BaseController
    {
        public IActionResult Index()
        {
            ViewBag.Title = "Audiophilosophie | Kategorie";
            return View();
        }

        public IActionResult Views()
        {
            ViewBag.Title = "Audiophilosophie | Kategorie";
            return View();
        }
    }
}
