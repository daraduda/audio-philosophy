using Microsoft.AspNetCore.Mvc;
using SoundSystem.Areas.Admin.Controllers.Attributes;

namespace SoundSystem.Areas.Admin.Controllers
{
    [Authenticate]
    public class SectionsController : BaseController
    {
        public IActionResult Section()
        {
            return View();
        }
    }
}
