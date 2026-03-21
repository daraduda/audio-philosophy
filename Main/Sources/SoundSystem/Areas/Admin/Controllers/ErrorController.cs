using System;
using Microsoft.AspNetCore.Mvc;

namespace SoundSystem.Areas.Admin.Controllers
{
    public class ErrorsController : BaseController
    {
        public IActionResult General(Exception exception)
        {
            return View("Error", exception);
        }
    }
}
