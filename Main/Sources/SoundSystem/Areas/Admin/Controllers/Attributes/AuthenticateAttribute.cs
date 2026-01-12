using System.Globalization;
using System.Threading;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web;

using Model;
using SoundSystem.Areas.Admin.Common;
using SoundSystem.Areas.Admin.Managers;

namespace SoundSystem.Areas.Admin.Controllers.Attributes
{
	public class Authenticate : ActionFilterAttribute
	{
		public static Users Users { get; set; }

		public static bool IsAuthenticate { get; set; }

		public override void OnActionExecuting(ActionExecutingContext filterContext)
		{
			var membership = new Membership();

			filterContext.Controller.ViewBag.IsAuthenticate = false;

			if(membership.InitUser())
			{
				Users = membership.Users;
				filterContext.Controller.ViewBag.IsAuthenticate = true;

			    var culterInfoSession = HttpContext.Current.Session[Constants.AdminCultureInfoSessionConst];

                if (culterInfoSession == null)
                {
                    HttpContext.Current.Session.Add(Constants.AdminCultureInfoSessionConst, Thread.CurrentThread.CurrentCulture);                    
                }

                culterInfoSession = HttpContext.Current.Session[Constants.AdminCultureInfoSessionConst];

                CultureInfo culture = new CultureInfo(culterInfoSession.ToString());
			    Thread.CurrentThread.CurrentCulture = culture;
			    Thread.CurrentThread.CurrentUICulture = culture;

			    IsAuthenticate = true;
            }
			else
			{
				filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new {controller = "Users", action = "LogOn"}));
			}

			base.OnActionExecuting(filterContext);
		}
	}
}