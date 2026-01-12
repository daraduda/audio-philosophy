using System.Web.Mvc;
using System.Web.Routing;

using SoundSystem.Areas.Admin.Managers;

namespace SoundSystem.Areas.Admin.Controllers.Attributes
{
	public class UserInfoAttribute : ActionFilterAttribute
	{
		public override void OnResultExecuting(ResultExecutingContext filterContext)
		{
			var membership = new Membership();

			if (membership.InitUser())
				filterContext.Controller.ViewBag.User = membership.Users;
			else
				filterContext.Result = new RedirectToRouteResult("logon", new RouteValueDictionary(new { controller = "Users", action = "LogOn" }));

			base.OnResultExecuting(filterContext);
		}
	}
}