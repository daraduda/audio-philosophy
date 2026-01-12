using System.Web;
using System.Web.Mvc;

namespace SoundSystem.Controllers
{
	public sealed class ErrorsController : Controller
	{
		public ActionResult NotFound()
		{
			ActionResult result;

			object model = Request.Url.PathAndQuery;

			if (!Request.IsAjaxRequest())
				result = View("NotFound");
			else
				result = PartialView("NotFound");

			return result;
		}

		public ActionResult Exceptions()
		{
			ActionResult result;

			object model = Request.Url.PathAndQuery;

			HttpException exept = (HttpException)this.RouteData.Values["error"];
			ViewBag.Error = ":: " + exept.Message + " :: ";

			if (!Request.IsAjaxRequest())
				result = View(model);
			else
				result = PartialView("Exceptions");

			return result;
		}

		public ActionResult General()
		{
			ActionResult result;

			object model = Request.Url.PathAndQuery;

			HttpException exept = (HttpException)this.RouteData.Values["error"];
			//ViewBag.Error = ":: " + exept.Message + " :: ";

			if (!Request.IsAjaxRequest())
				result = PartialView(model);
			else
				result = PartialView("General");

			return result;
		}
	}
}