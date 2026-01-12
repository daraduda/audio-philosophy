using System.IO;
using System.Web;

using Admin.Controllers.Utils;

namespace Admin.Controllers.Helper
{
	public static class FileManagerHelper
	{
		public static string GetImagePath(string directoryName, string fileName)
		{
			return WebConfig.FileUploadPath + directoryName + @"\" + fileName;
		}

		public static string GetPhysicalImagePath(string directoryName, string fileName)
		{
			string fullPath = HttpContext.Current.Server.MapPath(WebConfig.FileUploadPath) + directoryName + @"\" + fileName;

			DirectoryInfo directoryInfo = new DirectoryInfo(fullPath);

			return directoryInfo.FullName;
		}

		public static string GetImageUrlLink(string directoryName, string fileName)
		{
			string virtualPath = (WebConfig.FileUploadPath + directoryName + "/" + fileName).Replace("~", "");

			return HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Host + virtualPath;
		}
	}
}