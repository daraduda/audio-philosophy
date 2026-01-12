using System.Web.Mvc;

namespace SoundSystem.Controllers
{
	public class ItemsController : BaseController
	{
		public ActionResult List(int id, string slug)
		{
			ViewBag.Title = "Products List";

			int.TryParse(RouteData.Values["id"].ToString(), out id);

			ViewBag.CategoryId = id;

			return View();
		}

		public ActionResult Views(int id, string slug)
		{
			ViewBag.Title = "Products Views";

			int.TryParse(RouteData.Values["id"].ToString(), out id);

			ViewBag.ItemsId = id;

			return View();
		}
	}
}
