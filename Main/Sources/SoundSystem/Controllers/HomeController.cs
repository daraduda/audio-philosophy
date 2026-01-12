using System.Linq;
using System.Web.Mvc;
using Model;

namespace SoundSystem.Controllers
{
	public class HomeController : BaseController
	{
		public ActionResult Default()
		{
			ViewBag.Title = "Audiophilosophie | Home";

			return View();
		}

		public ActionResult HtmlPage(string codeName)
		{
			ViewBag.Title = "Audiophilosophie | Home";

			ViewBag.Html = ManagerRepository.HtmlContentRepository.GetHtmlContent(codeName).Translations.SingleOrDefault().Html;

			return View();
		}

		public ActionResult Index()
		{
			ViewBag.Title = "Audiophilosophie | Home";

		    ViewBag.HtmlLosung = ManagerRepository.HtmlContentRepository.GetHtmlContent("losung_html_code").Translations.SingleOrDefault().Html;

			return View();
		}

		public ActionResult Story()
		{
			ViewBag.Title = "Audiophilosophie | Story";

			HtmlContents html = ManagerRepository.HtmlContentRepository.GetHtmlContent("story_html_code");

			return View(html);
		}
	}
}
