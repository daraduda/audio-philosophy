using System.Web.Mvc;
using SoundSystem.Areas.Admin.Controllers.Attributes;

namespace SoundSystem.Areas.Admin.Controllers
{
	[Authenticate]
	public class SectionsController : BaseController
	{
		public ActionResult Section()
		{
			return View();
		}
	}
}
