using System;
using System.IO;
using System.Web.Mvc;

using BizicoSoft.Solution.Web.Logger;

using Model;
using Model.Filters;
using Model.Properties;
using SoundSystem.Areas.Admin.Common;
using SoundSystem.Areas.Admin.Controllers.Attributes;
using SoundSystem.Areas.Admin.Controllers.Utils;

namespace SoundSystem.Areas.Admin.Controllers
{
	[Authenticate]
	public class FileManagerController : BaseController
	{
		[Breadcrumb("List", 1)]
		public ActionResult List(FileManagerFilter filter, ModelEnums.PartialTypeEnum partialTypeEnum, string path)
		{
			filter.PartialTypeTypeEnum = partialTypeEnum;

			if(partialTypeEnum == ModelEnums.PartialTypeEnum.Directory)
			{
				filter.DirectoryInfos = FileTransfer.GetDirectoryInfos();
				filter.Directories = FileTransfer.GetDirectories();
			}
			else if(partialTypeEnum == ModelEnums.PartialTypeEnum.Files)
			{
				filter.DirectoryInfo = FileTransfer.GetDirectoryInfo(path);
				filter.FileInfos = filter.DirectoryInfo.GetFiles();
			}

			return View(filter);
		}

		[Breadcrumb("View", 2)]
		public ActionResult Views(string path)
		{
			FileInfo fileInfo = FileTransfer.GetFileInfo(path);

			return View(fileInfo);
		}

		[Breadcrumb("Add", 3)]
		public ActionResult AddDirectory()
		{
			return View();
		}

		[AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
		public ActionResult AddDirectory(FormCollection formCollection)
		{
			try
			{
				string directoryName = formCollection["DirectoryNameTextBox"];

				FileTransfer.CreateDirectory(directoryName);

				TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

				return RedirectToAction("List", new { partialTypeEnum = ModelEnums.PartialTypeEnum.Directory });
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("FileManagerController. Action - AddDirectory", exception);
				LoggerManager.LogEmail.Error("FileManagerController. Action - AddDirectory", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.CreateError;

			return View();
		}

		[Breadcrumb("Add", 3)]
		public ActionResult AddFiles(string directory)
		{
			ViewBag.Directory = directory;

			return View();
		}

		[AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
		public ActionResult Addfiles(FormCollection formCollection)
		{
			try
			{
				string fullFileName = "";
				string directoryName = formCollection["DirectoryNameHidden"];
				FileTransfer.Upload(Request, directoryName);

				TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

				foreach(var uploadFileInfo in FileTransfer.GetUplaodFileInfos())
				{
					fullFileName = uploadFileInfo.FullFilePath;
				}

				return RedirectToAction("Views", new { path = fullFileName });
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("FilesController. Action - Add", exception);
				LoggerManager.LogEmail.Error("FilesController. Action - Add", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.SaveError;

			return View();
		}

		public ActionResult Delete(string name, ModelEnums.PartialTypeEnum partialTypeEnum)
		{
			try
			{
				if (partialTypeEnum == ModelEnums.PartialTypeEnum.Files)
				{
					FileInfo fileInfo = FileTransfer.GetFileInfo(name);

					if (FileTransfer.DeleteFile(name))
					{
						TempData.Add(Constants.ConstMessages, ValidateResources.DeleteMessage);

						return RedirectToAction("List", new { partialTypeEnum = ModelEnums.PartialTypeEnum.Files, path = fileInfo.DirectoryName });
					}
				}
				else if (partialTypeEnum == ModelEnums.PartialTypeEnum.Directory)
				{
					if (FileTransfer.DeleteFile(name))
					{
						TempData.Add(Constants.ConstMessages, ValidateResources.DeleteMessage);

						return RedirectToAction("List", new { partialTypeEnum = ModelEnums.PartialTypeEnum.Directory });
					}
				}
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("FileManagerController. Action - Delete", exception);
				LoggerManager.LogEmail.Error("FileManagerController. Action - Delete", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.DeleteError;

			return RedirectToAction("List", new { partialTypeEnum = ModelEnums.PartialTypeEnum.Directory });
		}
	}
}
