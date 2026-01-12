using System;
using System.Globalization;
using System.Web.Mvc;
using SoundSystem.Areas.Admin.Common;

namespace SoundSystem.Areas.Admin.Controllers.Helper
{
	public static class LocalizationHelper
	{
		public static bool IsCurrentController(string controllerName, ViewContext viewContext)
		{
			if (viewContext == null || string.IsNullOrEmpty(controllerName))
				return false;

			string normalizedControllerName = controllerName.EndsWith("Controller") ? controllerName : string.Format("{0}Controller", controllerName);

			if (viewContext.Controller.GetType().Name.Equals(normalizedControllerName, StringComparison.InvariantCultureIgnoreCase))
				return true;

			return false;
		}

		public static bool IsCurrentControllerAndAction(string controllerName, string actionName, ViewContext viewContext)
		{
			if (!IsCurrentController(controllerName, viewContext) || viewContext == null || string.IsNullOrEmpty(actionName))
				return false;

			if (viewContext.Controller.ValueProvider.GetValue("action").AttemptedValue.Equals(actionName, StringComparison.InvariantCultureIgnoreCase))
				return true;

			return false;
		}

		public static string GetCurrentCultureDateTime(DateTime dateTime)
		{
            //TODO: this code was't verified
		    var name = System.Web.HttpContext.Current.Session[Constants.AdminCultureInfoSessionConst].ToString();

		    return dateTime.ToString(CultureInfo.CreateSpecificCulture(name));
		}
	}
}