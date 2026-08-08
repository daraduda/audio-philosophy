using System.Globalization;
using System.Threading;
using Microsoft.AspNetCore.Mvc.Filters;
using SoundSystem.Infrastructure.Admin;

namespace SoundSystem.Controllers.Attributes
{
    public class LanguageAttribute : ActionFilterAttribute
    {
        public static CultureInfo? CultureInfo { get; set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            var cultureInfoName = session.GetString(AdminConstants.CultureInfo);

            if (string.IsNullOrEmpty(cultureInfoName))
            {
                cultureInfoName = "ru";
                session.SetString(AdminConstants.CultureInfo, cultureInfoName);
            }

            var cultureInfo = new CultureInfo(cultureInfoName);
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(cultureInfo.Name);
            CultureInfo = cultureInfo;

            base.OnActionExecuting(filterContext);
        }
    }
}
