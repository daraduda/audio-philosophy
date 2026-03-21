using System;
using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoundSystem.Areas.Admin.Common;
using SoundSystem.Infrastructure;

namespace SoundSystem.Areas.Admin.Controllers.Helper
{
    public static class LocalizationHelper
    {
        public static bool IsCurrentController(string controllerName, ViewContext viewContext)
        {
            if (viewContext == null || string.IsNullOrEmpty(controllerName))
                return false;

            string normalizedControllerName = controllerName.EndsWith("Controller")
                ? controllerName
                : string.Format("{0}Controller", controllerName);

            if (viewContext.ActionDescriptor.RouteValues.TryGetValue("controller", out var current))
                return string.Equals(current + "Controller", normalizedControllerName, StringComparison.OrdinalIgnoreCase);

            return false;
        }

        public static bool IsCurrentControllerAndAction(string controllerName, string actionName, ViewContext viewContext)
        {
            if (!IsCurrentController(controllerName, viewContext) || viewContext == null || string.IsNullOrEmpty(actionName))
                return false;

            if (viewContext.ActionDescriptor.RouteValues.TryGetValue("action", out var action))
                return string.Equals(action, actionName, StringComparison.OrdinalIgnoreCase);

            return false;
        }

        public static string GetCurrentCultureDateTime(DateTime dateTime)
        {
            var name = ServiceLocator.CurrentHttpContext?.Session.GetString(Constants.AdminCultureInfoSessionConst) ?? "en-US";
            return dateTime.ToString(CultureInfo.CreateSpecificCulture(name));
        }
    }
}
