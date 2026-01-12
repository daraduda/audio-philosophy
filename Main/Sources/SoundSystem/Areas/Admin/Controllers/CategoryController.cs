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
using SoundSystem.Areas.Admin.Controllers.Utils;
using System.Threading;
using Model.Properties;

namespace SoundSystem.Areas.Admin.Controllers
{
    [Authenticate]
    public class CategoryController : BaseController
	{
		[Breadcrumb("List", 1)]
		public ActionResult List(CategoryFilter filter, int page = 1)
		{
			filter.Year = DateTime.Now.Year;
            filter.CultureInfo = new CultureInfo(Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName);
            filter.PageNumber = page;
			filter.PageSize = WebConfig.PageSize;

			PagedList<Category> categories = ManagerRepository.CategoryRepository.GetCategories(filter);

			return View(categories);
		}

		[Breadcrumb("View", 2)]
        //public ActionResult Views(int id, ItemFilter filter, int page = 1)
        public ActionResult Views(int id)
        {
            //filter.Year = DateTime.Now.Year;
            //filter.CultureInfo = new CultureInfo("de");
            //filter.PageNumber = page;
            //filter.PageSize = WebConfig.PageSize;

            //PagedList<Items> items = ManagerRepository.ItemsRepository.GetItemsByCategory(id, filter);

            //Category category = ManagerRepository.CategoryRepository.GetCategory(id);
            //ViewBag.Name = category.Translations[0].Name;

            //return View(items);
            return RedirectToAction("List", "Articles", new { id = id});
        }

		[Breadcrumb("Add", 3)]
		public ActionResult Add()
		{
            ViewBag.CurrentCulture = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;

            return View(new Category());
		}

		[AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
		public ActionResult Add(Category category, FormCollection formCollection)
		{
            var categoryTranslations = new CategoryTranslations();

            category.CreateDate = DateTime.Now;
		    category.Translations = new List<CategoryTranslations>();

            category.ImagePath = String.IsNullOrEmpty(Request.Files[0].FileName) 
                ? FileTransfer.ImageDefaultCategory 
                : FileTransfer.ImagesDirectoryCategoryFull + Request.Files[0].FileName;            

            categoryTranslations.LanguageCode = formCollection["SelectLanguageHidden"];
            categoryTranslations.Name = formCollection["TitleTextBox"];
            categoryTranslations.Html = formCollection["HtmlTextArea"];
            category.Translations.Add(categoryTranslations);

            try
			{
                FileTransfer.Upload(Request, FileTransfer.ImagesDirectoryCategoryPath);

                ManagerRepository.CategoryRepository.Save(category);

                TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

				return RedirectToAction("Views", new { id = category.Id });
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("CategoryController.Action - Add", exception);
				LoggerManager.LogEmail.Error("CategoryController.Action - Add", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.SaveError;

			return View(category);
		}

		[Breadcrumb("Edit", 4)]
		public ActionResult Edit(int id)
		{
			Category category = ManagerRepository.CategoryRepository.GetCategory(id);

            ViewBag.CurrentCulture = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;

            return View(category);
		}

		[AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
		public ActionResult Edit(Category category, FormCollection formCollection)
		{
            string fileName = Request.Files[0].FileName;

            category = ManagerRepository.CategoryRepository.GetCategory(category.Id);

            category.Translations[0].Name = formCollection["TitleTextBox"];
            category.Translations[0].Html = formCollection["HtmlTextArea"];
            category.IsShowCategory = formCollection["IsShowCategory"].Contains("true");

            if (!string.IsNullOrEmpty(fileName))
            {
                category.ImagePath = FileTransfer.ImagesDirectoryCategoryFull + fileName;
                FileTransfer.Upload(Request, FileTransfer.ImagesDirectoryCategoryPath);
            }

            try
			{
                ManagerRepository.CategoryRepository.Save(category);

                TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

                return RedirectToAction("Views", new { id = category.Id });
            }
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("CategoryController.Action - Edit", exception);
				LoggerManager.LogEmail.Error("CategoryController.Action - Edit", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.SaveError;

			return View(category);
		}

        public ActionResult DeleteAll(int id)
        {
            Category category = ManagerRepository.CategoryRepository.GetCategory(id);

            for(int i = category.Items.Count - 1; i >= 0; i--)
            {
                Items item = ManagerRepository.ItemsRepository.GetItems(category.Items[i].Id);

                List<Photos> list = new List<Photos>(item.Photos);

                ManagerRepository.ItemsRepository.Remove(item);

                foreach (var photo in list)
                {
                    ManagerRepository.PhotosRepository.Remove(photo);
                }
            }

            ManagerRepository.CategoryRepository.Remove(category);

            try
            {
                TempData.Add(Constants.ConstMessages, ValidateResources.DeleteMessage);

                return RedirectToAction("List");
            }
            catch (Exception exception)
            {
                LoggerManager.LogFile.Error("CategoryController.Action - Delete", exception);
                LoggerManager.LogEmail.Error("CategoryController.Action - Delete", exception);
            }

            ViewBag.IsError = true;
            ViewBag.Message = ValidateResources.DeleteError;

            return RedirectToAction("Views", new { id });
        }

        public ActionResult Delete(int id)
		{
            Category category = ManagerRepository.CategoryRepository.GetCategory(id);

            try
			{
                ManagerRepository.CategoryRepository.Remove(category);

                TempData.Add(Constants.ConstMessages, ValidateResources.DeleteMessage);

				return RedirectToAction("List");
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("CategoryController.Action - Delete", exception);
				LoggerManager.LogEmail.Error("CategoryController.Action - Delete", exception);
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
