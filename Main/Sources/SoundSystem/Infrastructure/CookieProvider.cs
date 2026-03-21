using System;
using Microsoft.AspNetCore.Http;

namespace BizicoSoft.Solution.Web.Cookie
{
    public interface ICookieProvider
    {
        void SetValue(string key, string value, DateTime expiry);
        string GetValue(string key);
        void Remove(string key);
    }

    public class CookieProvider : ICookieProvider
    {
        private static IHttpContextAccessor? _accessor;

        public static void Configure(IHttpContextAccessor accessor) => _accessor = accessor;

        private HttpContext? Context => _accessor?.HttpContext;

        public void SetValue(string key, string value, DateTime expiry)
            => Context?.Response.Cookies.Append(key, value, new CookieOptions { Expires = expiry });

        public string GetValue(string key)
            => Context?.Request.Cookies[key] ?? string.Empty;

        public void Remove(string key)
            => Context?.Response.Cookies.Delete(key);
    }
}
