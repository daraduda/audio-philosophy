using System.Globalization;
using System.Threading;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Model;
using SoundSystem.Areas.Admin.Common;
using SoundSystem.Areas.Admin.Managers;

namespace SoundSystem.Areas.Admin.Controllers.Attributes
{
    public class Authenticate : ActionFilterAttribute
    {
        public static Users? Users { get; set; }
        public static bool IsAuthenticate { get; set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var membership = new Membership();
            ((Controller)filterContext.Controller).ViewBag.IsAuthenticate = false;

            if (membership.InitUser())
            {
                Users = membership.Users;
                ((Controller)filterContext.Controller).ViewBag.IsAuthenticate = true;

                var session = filterContext.HttpContext.Session;
                var cultureName = session.GetString(Constants.AdminCultureInfoSessionConst);

                if (string.IsNullOrEmpty(cultureName))
                {
                    cultureName = Thread.CurrentThread.CurrentCulture.Name;
                    session.SetString(Constants.AdminCultureInfoSessionConst, cultureName);
                }

                var culture = new CultureInfo(cultureName);
                Thread.CurrentThread.CurrentCulture = culture;
                Thread.CurrentThread.CurrentUICulture = culture;

                IsAuthenticate = true;
            }
            else
            {
                filterContext.Result = new RedirectToActionResult("LogOn", "Users", new { area = "Admin" });
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
