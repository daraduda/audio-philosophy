using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using SoundSystem.Controllers;
using System.Web;
using System;
using System.Net.Http.Formatting;
using System.Threading;
using BizicoSoft.Solution.Web.Logger;

namespace SoundSystem
{
	public class WebApiApplication : HttpApplication
	{
		protected void Application_Start()
		{
			LoggerManager.InitLogger();

			AreaRegistration.RegisterAllAreas();

			WebApiConfig.Register(GlobalConfiguration.Configuration);
			FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
			RouteConfig.RegisterRoutes(RouteTable.Routes);
			BundleConfig.RegisterBundles(BundleTable.Bundles);

			GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
			GlobalConfiguration.Configuration.Formatters.Remove(GlobalConfiguration.Configuration.Formatters.XmlFormatter);
			GlobalConfiguration.Configuration.Formatters.JsonFormatter.MediaTypeMappings.Add(new QueryStringMapping("json", "true", "application/json"));
		}

		private void Application_BeginRequest(Object source, EventArgs e)
		{
			HttpApplication application = (HttpApplication)source;
			HttpContext context = application.Context;

			if (Request.UserLanguages != null && (context.Request.UserLanguages != null && Request.UserLanguages.Length > 0))
			{
				var culture = Request.UserLanguages[0];
				Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(culture);
				Thread.CurrentThread.CurrentUICulture = Thread.CurrentThread.CurrentCulture;
			}
		}

		protected void Application_Error(object sender, EventArgs e)
		{
			var exception = Server.GetLastError();
			var httpException = exception as HttpException;

			Response.Clear();
			Server.ClearError();

			var routeData = new RouteData();
			routeData.Values["controller"] = "Errors";
			routeData.Values["action"] = "General";
			routeData.Values["exception"] = exception;
			routeData.DataTokens.Add("namespaces", new string[] { "Controllers" });

			LoggerManager.InitCustomThreadContextProperties(Request, exception, httpException);
			LoggerManager.LogFile.Error("Global.asax error.");
			LoggerManager.LogEmail.Error("Global.asax error.");

			IController errorsController = new ErrorsController();
			var wrapper = new HttpContextWrapper(Context);

			var requestContext = new RequestContext(wrapper, routeData);
			errorsController.Execute(requestContext);
		}
	}
}
