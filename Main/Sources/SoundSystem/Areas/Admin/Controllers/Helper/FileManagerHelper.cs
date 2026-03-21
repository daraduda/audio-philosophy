using System.IO;
using Admin.Controllers.Utils;
using SoundSystem.Infrastructure;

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
            var env = ServiceLocator.WebHostEnvironment;
            if (env == null) return string.Empty;
            string fullPath = Path.Combine(env.ContentRootPath, WebConfig.FileUploadPath.TrimStart('~', '/'), directoryName, fileName);
            return new DirectoryInfo(fullPath).FullName;
        }

        public static string GetImageUrlLink(string directoryName, string fileName)
        {
            var ctx = ServiceLocator.CurrentHttpContext;
            if (ctx == null) return string.Empty;
            string virtualPath = (WebConfig.FileUploadPath + directoryName + "/" + fileName).Replace("~", "");
            return $"{ctx.Request.Scheme}://{ctx.Request.Host}{virtualPath}";
        }
    }
}
