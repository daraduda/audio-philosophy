using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SoundSystem.Areas.Admin.Managers;

namespace SoundSystem.Areas.Admin.Controllers.Attributes
{
    public class UserInfoAttribute : ActionFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            var membership = new Membership();

            if (membership.InitUser())
                ((Controller)filterContext.Controller).ViewBag.User = membership.Users;
            else
                filterContext.Result = new RedirectToActionResult("LogOn", "Users", new { area = "Admin" });

            base.OnResultExecuting(filterContext);
        }
    }
}
