using System.Web.Mvc;
using SoundSystem.Areas.Admin.Controllers.Attributes;

namespace SoundSystem.Areas.Admin.Controllers
{
	[Authenticate]
	public class HomeController : BaseController
	{
		public ActionResult Dashboard()
		{
			return View();
		}
	}
}