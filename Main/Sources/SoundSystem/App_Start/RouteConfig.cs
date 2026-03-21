using System.Web.Mvc;
using System.Web.Routing;

namespace SoundSystem
{
	public class RouteConfig
	{
		public static void RegisterRoutes(RouteCollection routes)
		{
			routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

			routes.MapRoute("ap-categories", "products/{id}/{slug}", new { controller = "Items", action = "List", id = UrlParameter.Optional, slug = "" });
			routes.MapRoute("ap-products", "product/{id}/{slug}", new { controller = "Items", action = "Views", id = UrlParameter.Optional, slug = "" });

			routes.MapRoute("Default",
				"{controller}/{action}/{id}",
				new { controller = "Home", action = "Index", id = UrlParameter.Optional },
				new[] { "SoundSystem.Controllers" }
			);

		    routes.MapRoute("ap-category", "products", new { controller = "Category", action = "Index", id = UrlParameter.Optional });
        }
	}
}