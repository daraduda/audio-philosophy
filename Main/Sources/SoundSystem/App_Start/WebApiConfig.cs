using System.Web.Http;

namespace SoundSystem
{
	public static class WebApiConfig
	{
		public static void Register(HttpConfiguration config)
		{
			//config.MapHttpAttributeRoutes();

			config.Routes.MapHttpRoute("DefaultApi", "api/v1/{controller}/{action}/{id}", new { id = RouteParameter.Optional });
		}
	}
}
