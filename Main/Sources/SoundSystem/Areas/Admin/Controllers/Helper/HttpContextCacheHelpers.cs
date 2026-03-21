using System;
using Microsoft.Extensions.Caching.Memory;
using SoundSystem.Areas.Admin.Common;
using SoundSystem.Infrastructure;

namespace SoundSystem.Areas.Admin.Controllers.Helper
{
	public static class HttpContextCacheHelpers
	{
		public static void SetMessage(string message)
		{
			ServiceLocator.MemoryCache?.Set(MessageKey, message, TimeSpan.FromMinutes(5));
		}

		public static string GetMessage()
		{
			string message = string.Empty;
			if (ServiceLocator.MemoryCache != null &&
				ServiceLocator.MemoryCache.TryGetValue(MessageKey, out string? cached))
			{
				message = cached ?? string.Empty;
				ServiceLocator.MemoryCache.Remove(MessageKey);
			}
			return message;
		}

		public static void SetIsError(bool isError)
		{
			ServiceLocator.MemoryCache?.Set(IsErrorKey, isError, TimeSpan.FromMinutes(5));
		}

		public static bool GetIsError()
		{
			bool isError = false;
			if (ServiceLocator.MemoryCache != null &&
				ServiceLocator.MemoryCache.TryGetValue(IsErrorKey, out bool cached))
			{
				isError = cached;
				ServiceLocator.MemoryCache.Remove(IsErrorKey);
			}
			return isError;
		}

		private static string MessageKey => Constants.MessageCacheKey;
		private static string IsErrorKey => Constants.IsErrorKey;
	}
}
