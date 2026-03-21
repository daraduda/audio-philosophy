using Microsoft.AspNetCore.Mvc;

namespace SoundSystem.Controllers
{
    public sealed class ErrorsController : Controller
    {
        public IActionResult NotFound()
        {
            string model = Request.Path.Value + Request.QueryString.Value;
            bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            if (!isAjax)
                return View("NotFound", model);
            else
                return PartialView("NotFound", model);
        }

        public IActionResult Exceptions()
        {
            string model = Request.Path.Value + Request.QueryString.Value;
            ViewBag.Error = RouteData.Values["error"]?.ToString() ?? string.Empty;

            bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!isAjax)
                return View(model);
            else
                return PartialView("Exceptions", model);
        }

        public IActionResult General()
        {
            string model = Request.Path.Value + Request.QueryString.Value;
            bool isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!isAjax)
                return PartialView(model);
            else
                return PartialView("General", model);
        }
    }
}
