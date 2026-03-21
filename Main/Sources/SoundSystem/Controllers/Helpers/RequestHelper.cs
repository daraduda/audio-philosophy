using SoundSystem.Infrastructure;

namespace SoundSystem.Controllers.Helpers
{
    public static class RequestHelper
    {
        public static string GetBaseUrl()
        {
            var context = ServiceLocator.CurrentHttpContext;
            if (context == null)
                return string.Empty;

            var request = context.Request;
            return $"{request.Scheme}://{request.Host}{request.PathBase}/";
        }
    }
}
