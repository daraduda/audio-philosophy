using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

using Admin.Controllers.Utils;

using BizicoSoft.Core.Paging;
using BizicoSoft.Solution.Web.Logger;

using Model;
using Model.Filters;
using SoundSystem.Areas.Admin.Common;
using SoundSystem.Areas.Admin.Controllers.Attributes;
using SoundSystem.Areas.Admin.Controllers.Helper;
using SoundSystem.Areas.Admin.Controllers.Utils;
using System.Threading;
using Model.Properties;

namespace SoundSystem.Areas.Admin.Controllers
{
    [Authenticate]
    public class ArticlesController : BaseController
	{
		[Breadcrumb("List", 1)]
		public ActionResult List(int id, ItemFilter filter, int page = 1)
		{
			filter.Year = DateTime.Now.Year;
			filter.CultureInfo = new CultureInfo(Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName);
            filter.PageNumber = page;
			filter.PageSize = WebConfig.PageSize;

            PagedList<Items> items = ManagerRepository.ItemsRepository.GetItemsByCategory(id, filter);

            Category category = ManagerRepository.CategoryRepository.GetCategory(id);

            ViewBag.Id = id;
            ViewBag.Name = category.Translations[0].Name;
            ViewBag.CurrentCulture = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
            ViewBag.CategoryDelete = CommonResources.CategoryDelete;
            ViewBag.Deleted = CommonResources.Deleted;
            ViewBag.Yes = CommonResources.Yes;
            ViewBag.No = CommonResources.No;
            ViewBag.Cancel = CommonResources.Cancel;

            return View(items);
		}

		[Breadcrumb("View", 2)]
		public ActionResult Views(int id)
		{
            Items item = ManagerRepository.ItemsRepository.GetItems(id);

            ViewBag.ConfirmDelete = CommonResources.ConfirmDelete;

            return View(item);
        }

        [Breadcrumb("Add", 3)]
        public ActionResult Add(int id)
        {
            ViewBag.CurrentCulture = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;

            ViewBag.Add = CommonResources.Add;
            ViewBag.Cancel = CommonResources.Cancel;

            return View(new Items { Category = new Category { Id = id } });
        }

        [AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
        public ActionResult Add(int id, FormCollection formCollection)
        {
            Category category = ManagerRepository.CategoryRepository.GetCategory(id);

            List<Photos> listPhotos = new List<Photos>();
            List<Features> listFeatures = new List<Features>();

            int idMainPhotos = int.Parse(formCollection["IdMainPhotos"]);

            for (int i = 0; i < Request.Files.Count; i++)
            {
                Photos photos = new Photos
                {
                    IsMain = i == idMainPhotos,
                    Description = "Home Sound System",
                    FileName = FileTransfer.ImagesDirectoryFull + Request.Files[i].FileName,
                    CreateDate = DateTime.Now
                };

                listPhotos.Add(photos);
            }

            foreach (var item in formCollection.AllKeys.Where(x => x.Contains("features")))
            {
                Features features = ManagerRepository.FeaturesRepository.GetFeatures(int.Parse(formCollection[item]));

                listFeatures.Add(features);
            }

            Items items = new Items
            {
                Category = category,
                Photos = listPhotos,
                Features = listFeatures,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
                Name = formCollection["TitleTextBox"],
                Description = formCollection["DescriptionTextArea"],
                TechnologyDescription = formCollection["TechnologyDescriptionTextArea"]
            };

            try
            {
                FileTransfer.Upload(Request, FileTransfer.ImagesDirectoryPath);

                ManagerRepository.ItemsRepository.Save(items);

                TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

                return RedirectToAction("List", new { Id = id });
            }
            catch (Exception exception)
            {
                LoggerManager.LogFile.Error("CategoryController.Action - Add", exception);
                LoggerManager.LogEmail.Error("CategoryController.Action - Add", exception);
            }

            ViewBag.IsError = true;
            ViewBag.Message = ValidateResources.SaveError;

            return View(items);
        }

        [Breadcrumb("Edit", 4)]
		public ActionResult Edit(int id)
		{
            Items item = ManagerRepository.ItemsRepository.GetItems(id);

            ViewBag.CurrentCulture = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;

            ViewBag.Add = CommonResources.Add;
            ViewBag.Cancel = CommonResources.Cancel;

            return View(item);
		}

		[AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
		public ActionResult Edit(Items items, FormCollection formCollection)
		{
            List<Features> listFeatures = new List<Features>();

            foreach (var item in formCollection.AllKeys.Where(x => x.Contains("features")))
            {
                Features features = ManagerRepository.FeaturesRepository.GetFeatures(int.Parse(formCollection[item]));

                listFeatures.Add(features);
            }

            try
            {
                items = ManagerRepository.ItemsRepository.GetItems(items.Id);

                items.Name = formCollection["TitleTextBox"];
                items.Description = formCollection["DescriptionTextArea"];
                items.TechnologyDescription = formCollection["TechnologyDescriptionTextArea"];
                items.UpdateDate = DateTime.Now;
                items.Features = listFeatures;

                ManagerRepository.ItemsRepository.Save(items);

                TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

                return RedirectToAction("Views", new { id = items.Id });
            }
            catch (Exception exception)
            {
                LoggerManager.LogFile.Error("ArticlesController.Action - Edit", exception);
                LoggerManager.LogEmail.Error("ArticlesController.Action - Edit", exception);
            }

            ViewBag.IsError = true;
            ViewBag.Message = ValidateResources.SaveError;

            return View(items);
		}

	    [Breadcrumb("FeaturesViews", 3)]
	    public ActionResult ViewsFeatures(int id, int idItem)
	    {
	        Features features = ManagerRepository.FeaturesRepository.GetFeatures(id);

	        ViewBag.IdItem = idItem;

	        return View(features);
	    }

        [Breadcrumb("FeaturesEdit", 5)]
        public ActionResult EditFeatures(int id, int idItem)
        {
            Features features = ManagerRepository.FeaturesRepository.GetFeatures(id);

            ViewBag.IdItem = idItem;
            ViewBag.CurrentCulture = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;

            return View(features);
        }

        [AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
        public ActionResult EditFeatures(int id, int idItem, FormCollection formCollection)
        {
            Features features = ManagerRepository.FeaturesRepository.GetFeatures(id);

            try
            {
                features.Name = formCollection["TitleTextBox"];
                features.Value = formCollection["DescriptionTextArea"];

                ManagerRepository.FeaturesRepository.Save(features);

                TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

                return RedirectToAction("ViewsFeatures", new { id, idItem });
            }
            catch (Exception exception)
            {
                LoggerManager.LogFile.Error("ArticlesController.Action - EditFeatures", exception);
                LoggerManager.LogEmail.Error("ArticlesController.Action - EditFeatures", exception);
            }

            ViewBag.IsError = true;
            ViewBag.Message = ValidateResources.SaveError;

            return View(features);
        }

	    [Breadcrumb("Photos", 5)]
	    public ActionResult EditPhotos(int id, int idItem)
	    {
	        Photos photos = ManagerRepository.PhotosRepository.GetPhotos(id);

	        ViewBag.IdItem = idItem;
            ViewBag.CurrentCulture = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;

            return View(photos);
	    }

	    [AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
	    public ActionResult EditPhotos(int id, int idItem, FormCollection formCollection)
	    {
	        Photos photos = ManagerRepository.PhotosRepository.GetPhotos(id);
	        string fileName = Request.Files[0].FileName;
            bool isMain = formCollection["IsMain"].Contains("true");

            try
            {
                photos.Description = formCollection["TitleTextBox"];

                if (!string.IsNullOrEmpty(fileName))
                {
                    photos.FileName = FileTransfer.ImagesDirectoryFull + fileName;
                    FileTransfer.Upload(Request, FileTransfer.ImagesDirectoryPath);
                }

                if (photos.IsMain == !isMain)
                {
                    Items items = ManagerRepository.ItemsRepository.GetItems(idItem);

                    Photos photo = items.Photos.SingleOrDefault(p => p.IsMain);

                    if (photo != null)
                    {
                        photo.IsMain = false;
                        photos.IsMain = true;

                        ManagerRepository.PhotosRepository.Save(photo);
                    }
                }

                ManagerRepository.PhotosRepository.Save(photos);

                TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

	            return RedirectToAction("Edit", new { id = idItem });
	        }
	        catch (Exception exception)
	        {
	            LoggerManager.LogFile.Error("ArticlesController.Action - EditFeatures", exception);
	            LoggerManager.LogEmail.Error("ArticlesController.Action - EditFeatures", exception);
	        }

	        ViewBag.IsError = true;
	        ViewBag.Message = ValidateResources.SaveError;

	        return View(photos);
	    }

        public ActionResult GetFeatures()
        {
            IList<Features> features = ManagerRepository.FeaturesRepository.GetFeatures();

            return Json(features.Select(f => new { Id = f.Id, Name = f.Name, Value = f.Value }), JsonRequestBehavior.AllowGet);
        }

        public ActionResult Upload(HttpPostedFileBase file)
	    {
	        byte[] byteArray = FileTransfer.StreamToByteArray(file.InputStream);
	        string imageData = Convert.ToBase64String(byteArray);

            return new ContentResult
	        {
	            Content = imageData,
	            ContentType = "application/json",
	            ContentEncoding = Encoding.UTF8
	        };
	    }

        public ActionResult Delete(int id)
		{
		    Items items = ManagerRepository.ItemsRepository.GetItems(id);
		    List<Photos> list = new List<Photos>(items.Photos);
            int? CategoryId = items.CategoryId;

            try
			{
                ManagerRepository.ItemsRepository.Remove(items);

                foreach (var item in list)
                {
                    ManagerRepository.PhotosRepository.Remove(item);
                }

                TempData.Add(Constants.ConstMessages, ValidateResources.DeleteMessage);

				return RedirectToAction("List", new { Id = CategoryId });
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("ArticlesController.Action - Delete", exception);
				LoggerManager.LogEmail.Error("ArticlesController.Action - Delete", exception);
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
