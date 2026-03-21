using Microsoft.AspNetCore.Mvc;
using Model;

namespace SoundSystem.Controllers
{
    public class ContactsController : BaseController
    {
        public IActionResult Index()
        {
            ViewBag.Title = "Audio-Philosophi | Kontakt";
            HtmlContents contactHtmlContent = ManagerRepository.HtmlContentRepository.GetHtmlContent("contact_html_code");
            return View(contactHtmlContent);
        }
    }
}
