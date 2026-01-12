using System;
using System.Web.Mvc;

namespace SoundSystem.Areas.Admin.Controllers
{
	public class ErrorsController : BaseController
	{
		public ActionResult General(Exception exception)
		{
			return View("Error", exception);
		}
	}
}
