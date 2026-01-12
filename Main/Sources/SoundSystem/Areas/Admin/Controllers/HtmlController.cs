using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc;

using Admin.Controllers.Utils;

using BizicoSoft.Core.Paging;
using BizicoSoft.Solution.Web.Logger;

using Model;
using Model.Filters;
using Model.Translation;

using SoundSystem.Areas.Admin.Common;
using SoundSystem.Areas.Admin.Controllers.Attributes;
using SoundSystem.Areas.Admin.Controllers.Helper;
using System.Threading;
using Model.Properties;

namespace SoundSystem.Areas.Admin.Controllers
{
    [Authenticate]
    public class HtmlController : BaseController
	{
		[Breadcrumb("List", 1)]
		public ActionResult List(HtmlContentsFilter filter, int page = 1)
		{
			filter.Year = DateTime.Now.Year;
			filter.CultureInfo = new CultureInfo(Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName);
            filter.PageNumber = page;
			filter.PageSize = WebConfig.PageSize;

			PagedList<HtmlContents> htmlContents = ManagerRepository.HtmlContentRepository.GetHtmlContents(filter);

			return View(htmlContents);
		}

		[Breadcrumb("View", 2)]
		public ActionResult Views(int id)
		{
			HtmlContents htmlContents = ManagerRepository.HtmlContentRepository.GetHtmlContent(id);

			return View(htmlContents);
		}

		[Breadcrumb("Add", 3)]
		public ActionResult Add()
		{
			return View(new HtmlContents());
		}

		[AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
		public ActionResult Add(HtmlContents htmlContents, FormCollection formCollection)
		{
			htmlContents.CodeName = formCollection["UrlCodeTextBox"];
			htmlContents.CreateDate = DateTime.Now;
			htmlContents.Translations = new List<HtmlContentsTranslations>();

			var htmlContentsTranslations = new HtmlContentsTranslations();
			htmlContentsTranslations.LanguageCode = formCollection["SelectLanguageHidden"];
			htmlContentsTranslations.Name = formCollection["NameTextBox"];
			htmlContentsTranslations.Title = formCollection["TitleTextArea"];
			htmlContentsTranslations.Html = formCollection["HtmlTextArea"];
			htmlContents.Translations.Add(htmlContentsTranslations);

			try
			{

				ManagerRepository.HtmlContentRepository.Save(htmlContents);

				TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

				return RedirectToAction("Views", new { id = htmlContents.Id });
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("HtmlContentsController. Action - Add", exception);
				LoggerManager.LogEmail.Error("HtmlContentsController. Action - Add", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.SaveError;

			return View(htmlContents);
		}

		[Breadcrumb("Edit", 4)]
		public ActionResult Edit(int id)
		{
			HtmlContents htmlContents = ManagerRepository.HtmlContentRepository.GetHtmlContent(id);

			return View(htmlContents);
		}

		[AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
		public ActionResult Edit(HtmlContents htmlContents, FormCollection formCollection)
		{
			try
			{
				htmlContents = ManagerRepository.HtmlContentRepository.GetHtmlContent(htmlContents.Id);

				htmlContents.CodeName = formCollection["UrlCodeTextBox"];
				htmlContents.Translations[0].Name = formCollection["NameTextBox"];
				htmlContents.Translations[0].Title = formCollection["TitleTextArea"];
				htmlContents.Translations[0].Html = formCollection["HtmlTextArea"];

                ManagerRepository.HtmlContentRepository.Save(htmlContents);

                TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

				return RedirectToAction("Views", new { id = htmlContents.Id });
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("HtmlContentsController. Action - Edit", exception);
				LoggerManager.LogEmail.Error("HtmlContentsController. Action - Edit", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.SaveError;

			return View(htmlContents);
		}

		public ActionResult Delete(int id)
		{
			try
			{
				ManagerRepository.HtmlContentRepository.Remove(id);

				TempData.Add(Constants.ConstMessages, ValidateResources.DeleteMessage);

				return RedirectToAction("List");
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("HtmlContentsController. Action - Delete", exception);
				LoggerManager.LogEmail.Error("HtmlContentsController. Action - Delete", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.DeleteError;

			return RedirectToAction("Views", new { id });
		}

		public JsonResult GetSubSections(ModelEnums.PartitionEnum partitionEnum)
		{
			NavigationsFilter filter = new NavigationsFilter();

			IList<Navigations> navigations = ManagerRepository.NavigationsRepository.GetAllNavigations(filter);
			IList<SelectListItem> items = ControllerHelper.GetSubSections(navigations, partitionEnum);

			return Json(items);
		}
	}
}
