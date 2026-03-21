using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace SoundSystem.Controllers
{
    public class HomeController : BaseController
    {
        public IActionResult Default()
        {
            ViewBag.Title = "Audiophilosophie | Home";
            return View();
        }

        public IActionResult HtmlPage(string codeName)
        {
            ViewBag.Title = "Audiophilosophie | Home";
            ViewBag.Html = ManagerRepository.HtmlContentRepository.GetHtmlContent(codeName).Translations.SingleOrDefault()?.Html;
            return View();
        }

        public IActionResult Index()
        {
            ViewBag.Title = "Audiophilosophie | Home";
            ViewBag.HtmlLosung = ManagerRepository.HtmlContentRepository.GetHtmlContent("losung_html_code").Translations.SingleOrDefault()?.Html;
            return View();
        }

        public IActionResult Story()
        {
            ViewBag.Title = "Audiophilosophie | Story";
            HtmlContents html = ManagerRepository.HtmlContentRepository.GetHtmlContent("story_html_code");
            return View(html);
        }
    }
}
