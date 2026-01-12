using System.Web.Mvc;

namespace SoundSystem.Controllers
{
	public class CategoryController : BaseController
	{
		public ActionResult Index()
		{
			ViewBag.Title = "Audiophilosophie | Kategorie";

			return View();
		}

		public ActionResult Views()
		{
			ViewBag.Title = "Audiophilosophie | Kategorie";

			return View();
		}
	}
}
