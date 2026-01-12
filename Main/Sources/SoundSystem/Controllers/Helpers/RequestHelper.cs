using System.Web;

namespace SoundSystem.Controllers.Helpers
{
	public static class RequestHelper
	{
		public static string GetBaseUrl()
		{
		    string baseUrl = string.Empty;

            if (HttpContext.Current == null)
		        return string.Empty;

            HttpRequest request = HttpContext.Current.Request;
			string appUrl = HttpRuntime.AppDomainAppVirtualPath;

            if (!string.IsNullOrWhiteSpace(appUrl))
		    {
		        appUrl += "/";

		        baseUrl = $"{request.Url.Scheme}://{request.Url.Authority}{appUrl.Replace("//", "/")}";
		    }

		    return baseUrl;
		}
	}
}