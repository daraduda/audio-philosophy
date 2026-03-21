using System.Web.Mvc;

namespace SoundSystem.Areas.Admin
{
	internal static class RouteConfig
	{
		public static void RegisterRoutes(AreaRegistrationContext context)
		{
			context.MapRoute("Admin", "admin/{controller}/{action}/{id}/{subId}/{levelEnum}", new { area = "Admin", controller = "Home", action = "Dashboard", id = UrlParameter.Optional, subId = UrlParameter.Optional, levelEnum = UrlParameter.Optional }, new[] { "SoundSystem.Areas.Admin.Controllers" });
			//context.MapRoute("Admin", "Admin/{controller}/{action}/{id}/{subId}", new { action = "Index", id = UrlParameter.Optional, subId = UrlParameter.Optional }, new[] { "Admin.Controllers" });
		}
	}
}