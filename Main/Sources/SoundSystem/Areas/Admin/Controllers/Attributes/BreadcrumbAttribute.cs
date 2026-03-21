using System;
using System.Collections.Generic;
using BizicoSoft.Core.Managers.Breadcrumb;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Model.Properties;
using SoundSystem.Areas.Admin.Controllers.Helper;
using SoundSystem.Extensions;

namespace SoundSystem.Areas.Admin.Controllers.Attributes
{
    public class BreadcrumbAttribute : ActionFilterAttribute
    {
        public string Title { get; set; }
        public int Level { get; set; }

        private string breadcrumbItemTitle = string.Empty;

        public BreadcrumbAttribute(string title, int level)
        {
            Title = title;
            Level = level;
        }

        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            var controller = (Controller)filterContext.Controller;
            string breadcrumbText = controller.GetBreadcrumbText();

            if (!string.IsNullOrEmpty(Title))
            {
                if (Title.Contains("List")) Title = CommonResources.List;
                if (Title.Contains("View")) Title = CommonResources.Views;
                if (Title.Contains("Add")) Title = CommonResources.Add;
                if (Title.Contains("Edit")) Title = CommonResources.Edit;
                if (Title.Contains("FeaturesViews")) Title = $"{CommonResources.Views} {CommonResources.Features.ToLower()}";
                if (Title.Contains("FeaturesEdit")) Title = $"{CommonResources.Edit} {CommonResources.Features.ToLower()}";
                if (Title.Contains("Photos")) Title = $"{CommonResources.Edit} {CommonResources.Image.ToLower()}";
                breadcrumbItemTitle = string.Format(Title, breadcrumbText);
            }

            var session = filterContext.HttpContext.Session;
            var crumbs = session.GetObject<List<Breadcrumb>>("breadcrumbs") ?? new List<Breadcrumb>();
            var bcm = new BreadcrumbManager(crumbs);

            string rawUrl = filterContext.HttpContext.Request.Path.Value
                + filterContext.HttpContext.Request.QueryString.Value;

            Breadcrumb[] breadcrumbs = bcm.PushBreadcrumb(rawUrl, breadcrumbItemTitle, Level);
            session.SetObject("breadcrumbs", bcm.Breadcrumbs);

            controller.ViewBag.Breadcrumbs = breadcrumbs;
            controller.ViewData["breadcrumbs"] = breadcrumbs;

            base.OnResultExecuting(filterContext);
        }
    }
}
