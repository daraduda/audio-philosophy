using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using SoundSystem.Areas.Admin.Common;

namespace SoundSystem.Controllers.Attributes
{
	public class LanguageAttribute : ActionFilterAttribute
	{
		public static CultureInfo CultureInfo { get; set; }

		public override void OnActionExecuting(ActionExecutingContext filterContext)
		{
			if (HttpContext.Current.Session != null)
			{
				var cultureInfo = (CultureInfo) HttpContext.Current.Session[Constants.CultureInfo];

				if (cultureInfo == null)
				{
					string langName = "ru";

					////Пытаемся получить значения с HTTP заголовка
					//if(HttpContext.Current.Request.UserLanguages != null && HttpContext.Current.Request.UserLanguages.Length != 0)
					//{
					//	//Получаем список 
					//	langName = HttpContext.Current.Request.UserLanguages[0].Substring(0, 2);
					//}

					cultureInfo = new CultureInfo(langName);
					HttpContext.Current.Session[Constants.CultureInfo] = cultureInfo;
				}

				Thread.CurrentThread.CurrentUICulture = cultureInfo;
				Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(cultureInfo.Name);

				CultureInfo = cultureInfo;
			}

			base.OnActionExecuting(filterContext);
		}
	}
}