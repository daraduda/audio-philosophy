using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;

namespace SoundSystem.Infrastructure
{
    public static class ServiceLocator
    {
        public static IHttpContextAccessor? HttpContextAccessor { get; private set; }
        public static IWebHostEnvironment? WebHostEnvironment { get; private set; }
        public static IMemoryCache? MemoryCache { get; private set; }
        public static IConfiguration? Configuration { get; private set; }

        public static void Configure(
            IHttpContextAccessor accessor,
            IWebHostEnvironment env,
            IMemoryCache cache,
            IConfiguration configuration)
        {
            HttpContextAccessor = accessor;
            WebHostEnvironment = env;
            MemoryCache = cache;
            Configuration = configuration;
        }

        public static HttpContext? CurrentHttpContext => HttpContextAccessor?.HttpContext;
    }
}
