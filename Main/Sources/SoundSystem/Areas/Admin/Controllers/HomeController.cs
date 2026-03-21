using Microsoft.AspNetCore.Mvc;
using SoundSystem.Areas.Admin.Controllers.Attributes;

namespace SoundSystem.Areas.Admin.Controllers
{
    [Authenticate]
    public class HomeController : BaseController
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
