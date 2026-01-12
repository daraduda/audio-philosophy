using System.Web.Mvc;
using Model;

namespace SoundSystem.Controllers
{
	public class ContactsController : BaseController
	{
		public ActionResult Index()
		{
			ViewBag.Title = "Audio-Philosophi | Kontakt";

			HtmlContents contactHtmlContent = ManagerRepository.HtmlContentRepository.GetHtmlContent("contact_html_code");

			return View(contactHtmlContent);
		}
	}
}
