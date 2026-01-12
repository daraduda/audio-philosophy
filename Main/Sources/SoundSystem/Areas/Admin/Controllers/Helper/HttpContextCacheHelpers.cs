using System.Web;
using SoundSystem.Areas.Admin.Common;

namespace SoundSystem.Areas.Admin.Controllers.Helper
{
	public static class HttpContextCacheHelpers
	{
		public static void SetMessage(string message)
		{
			HttpContext.Current.Cache[MessageKey] = message;
		}

		public static string GetMessage()
		{
			string message = "";

			if (HttpContext.Current.Cache[MessageKey] != null)
			{
				message = HttpContext.Current.Cache[MessageKey].ToString();
				HttpContext.Current.Cache.Remove(MessageKey);
			}

			return message;
		}

		public static void SetIsError(bool isError)
		{
			HttpContext.Current.Cache[IsErrorKey] = isError;
		}

		public static bool GetIsError()
		{
			bool isError = false;

			if (HttpContext.Current.Cache[IsErrorKey] != null)
			{
				bool.TryParse(HttpContext.Current.Cache[IsErrorKey].ToString(), out isError);
				HttpContext.Current.Cache.Remove(IsErrorKey);
			}

			return isError;
		}

		private static string MessageKey
		{
			get { return Constants.MessageCacheKey; }
		}

		private static string IsErrorKey
		{
			get { return Constants.IsErrorKey; }
		}
	}
}