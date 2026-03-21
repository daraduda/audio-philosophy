using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Admin.Controllers.Utils;
using BizicoSoft.Core.Paging;
using BizicoSoft.Solution.Web.Logger;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using Model.Filters;
using Model.Properties;
using Model.Translation;
using SoundSystem.Areas.Admin.Common;
using SoundSystem.Areas.Admin.Controllers.Attributes;
using SoundSystem.Areas.Admin.Controllers.Helper;
using SoundSystem.Areas.Admin.Controllers.Utils;

namespace SoundSystem.Areas.Admin.Controllers
{
    [Authenticate]
    public class CategoryController : BaseController
    {
        [Breadcrumb("List", 1)]
        public IActionResult List(CategoryFilter filter, int page = 1)
        {
            filter.Year = DateTime.Now.Year;
            filter.CultureInfo = new CultureInfo(Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName);
            filter.PageNumber = page;
            filter.PageSize = WebConfig.PageSize;
            PagedList<Category> categories = ManagerRepository.CategoryRepository.GetCategories(filter);
            return View(categories);
        }

        [Breadcrumb("View", 2)]
        public IActionResult Views(int id)
        {
            return RedirectToAction("List", "Articles", new { id = id });
        }

        [Breadcrumb("Add", 3)]
        public IActionResult Add()
        {
            ViewBag.CurrentCulture = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
            return View(new Category());
        }

        [HttpPost]
        public IActionResult Add(Category category, IFormCollection formCollection)
        {
            var categoryTranslations = new CategoryTranslations();
            category.CreateDate = DateTime.Now;
            category.Translations = new List<CategoryTranslations>();

            var file0 = Request.Form.Files.Count > 0 ? Request.Form.Files[0] : null;
            category.ImagePath = (file0 == null || string.IsNullOrEmpty(file0.FileName))
                ? FileTransfer.ImageDefaultCategory
                : FileTransfer.ImagesDirectoryCategoryFull + file0.FileName;
            categoryTranslations.LanguageCode = formCollection["SelectLanguageHidden"]!;
            categoryTranslations.Name = formCollection["TitleTextBox"]!;
            categoryTranslations.Html = formCollection["HtmlTextArea"]!;
            category.Translations.Add(categoryTranslations);

            try
            {
                FileTransfer.Upload(Request, FileTransfer.ImagesDirectoryCategoryPath);
                ManagerRepository.CategoryRepository.Save(category);
                TempData[Constants.ConstMessages] = ValidateResources.SuccessMessage;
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
        public IActionResult Edit(int id)
        {
            Category category = ManagerRepository.CategoryRepository.GetCategory(id);
            ViewBag.CurrentCulture = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
            return View(category);
        }

        [HttpPost]
        public IActionResult Edit(Category category, IFormCollection formCollection)
        {
            var file0 = Request.Form.Files.Count > 0 ? Request.Form.Files[0] : null;
            string fileName = file0?.FileName ?? string.Empty;

            category = ManagerRepository.CategoryRepository.GetCategory(category.Id);
            category.Translations[0].Name = formCollection["TitleTextBox"]!;
            category.Translations[0].Html = formCollection["HtmlTextArea"]!;
            category.IsShowCategory = formCollection["IsShowCategory"].ToString().Contains("true");
            if (!string.IsNullOrEmpty(fileName))
            {
                category.ImagePath = FileTransfer.ImagesDirectoryCategoryFull + fileName;
                FileTransfer.Upload(Request, FileTransfer.ImagesDirectoryCategoryPath);
            }

            try
            {
                ManagerRepository.CategoryRepository.Save(category);
                TempData[Constants.ConstMessages] = ValidateResources.SuccessMessage;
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

        public IActionResult DeleteAll(int id)
        {
            Category category = ManagerRepository.CategoryRepository.GetCategory(id);
            for (int i = category.Items.Count - 1; i >= 0; i--)
            {
                Items item = ManagerRepository.ItemsRepository.GetItems(category.Items[i].Id);
                List<Photos> list = new List<Photos>(item.Photos);
                ManagerRepository.ItemsRepository.Remove(item);
                foreach (var photo in list)
                    ManagerRepository.PhotosRepository.Remove(photo);
            }

            ManagerRepository.CategoryRepository.Remove(category);

            try
            {
                TempData[Constants.ConstMessages] = ValidateResources.DeleteMessage;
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

        public IActionResult Delete(int id)
        {
            Category category = ManagerRepository.CategoryRepository.GetCategory(id);
            try
            {
                ManagerRepository.CategoryRepository.Remove(category);
                TempData[Constants.ConstMessages] = ValidateResources.DeleteMessage;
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
