using System;
using System.Web.Mvc;

using BizicoSoft.Core.Managers.Breadcrumb;
using Model.Properties;
using SoundSystem.Areas.Admin.Controllers.Helper;

namespace SoundSystem.Areas.Admin.Controllers.Attributes
{
	public class BreadcrumbAttribute : ActionFilterAttribute
	{
		public string Title { get; set; }
		public int Level { get; set; }

		private string breadcrumbItemTitle;

		public BreadcrumbAttribute(string title, int level)
		{
			Title = title;
			Level = level;
		}

		public override void OnResultExecuting(ResultExecutingContext filterContext)
		{
			var controller = (Controller) filterContext.Controller;

			string breadcrumbText = controller.GetBreadcrumbText();

			if (!string.IsNullOrEmpty(Title))
			{
				if(Title.Contains("List"))
					Title = CommonResources.List;
				if (Title.Contains("View"))
					Title = CommonResources.Views;
				if (Title.Contains("Add"))
					Title = CommonResources.Add;
			    if (Title.Contains("Edit"))
			        Title = CommonResources.Edit;
			    if (Title.Contains("FeaturesViews"))
			        Title = $"{CommonResources.Views} {CommonResources.Features.ToLower()}";
                if (Title.Contains("FeaturesEdit"))
			        Title = $"{CommonResources.Edit} {CommonResources.Features.ToLower()}";
			    if (Title.Contains("Photos"))
			        Title = $"{CommonResources.Edit} {CommonResources.Image.ToLower()}";

                breadcrumbItemTitle = String.Format(Title, breadcrumbText);
			}

			Breadcrumb[] breadcrumbs = GetBreadcrumbManager(filterContext)
				.PushBreadcrumb(
					filterContext.HttpContext.Request.RawUrl,
					breadcrumbItemTitle,
					Level);

			controller.ViewBag.Breadcrumbs = breadcrumbs;
		    controller.ViewData["breadcrumbs"] = breadcrumbs;

            base.OnResultExecuting(filterContext);
		}

		private static IBreadcrumbManager GetBreadcrumbManager(ResultExecutingContext filterContext)
		{
			var bcm = filterContext.HttpContext.Session["breadcrumbManager"] as IBreadcrumbManager;
			if (bcm == null)
			{
				bcm = new BreadcrumbManager();
				filterContext.HttpContext.Session["breadcrumbManager"] = bcm;
			}
			return bcm;
		}
	}
}