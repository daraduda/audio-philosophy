using System.Web.Mvc;
using SoundSystem.Controllers.Attributes;

namespace SoundSystem
{
	public class FilterConfig
	{
		public static void RegisterGlobalFilters(GlobalFilterCollection filters)
		{
			filters.Add(new LanguageAttribute());
			filters.Add(new HandleErrorAttribute());
		}
	}
}
