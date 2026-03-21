using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace SoundSystem.Extensions
{
    public static class SessionExtensions
    {
        public static T? GetObject<T>(this ISession session, string key) where T : class
        {
            var data = session.GetString(key);
            return data == null ? null : JsonSerializer.Deserialize<T>(data);
        }

        public static void SetObject<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }
    }
}
