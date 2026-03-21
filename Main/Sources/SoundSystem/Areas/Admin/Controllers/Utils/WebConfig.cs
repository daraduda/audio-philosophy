using SoundSystem.Infrastructure;

namespace Admin.Controllers.Utils
{
    public static class WebConfig
    {
        public static int PageSize
        {
            get
            {
                int.TryParse(ServiceLocator.Configuration?["AppSettings:PageSize"], out int ps);
                return ps > 0 ? ps : 10;
            }
        }

        public static string FileUploadPhisicalPath
            => ServiceLocator.Configuration?["AppSettings:FileUploadPhisicalPath"] ?? string.Empty;

        public static string FileUploadPath
            => ServiceLocator.Configuration?["AppSettings:FileUploadPath"] ?? "~/Content/Uploads/";

        public static string HostName
            => ServiceLocator.Configuration?["AppSettings:HostName"] ?? string.Empty;
    }
}