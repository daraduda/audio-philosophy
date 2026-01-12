using System;
using System.Globalization;
using System.Web.Mvc;

using Admin.Controllers.Utils;

using BizicoSoft.Solution.Web.Logger;

using Model;
using Model.Filters;

using SoundSystem.Areas.Admin.Common;
using SoundSystem.Areas.Admin.Controllers.Attributes;
using SoundSystem.Areas.Admin.Controllers.Helper;
using CryptographyHelper = SoundSystem.Areas.Admin.Controllers.Helper.CryptographyHelper;
using HttpContextCacheHelpers = SoundSystem.Areas.Admin.Helpers.HttpContextCacheHelpers;
using System.Threading;
using Model.Properties;

namespace SoundSystem.Areas.Admin.Controllers
{
	public class UsersController : BaseController
	{
		public ActionResult LogOn()
		{
            if (_membership.InitUser())
				return RedirectToAction("Dashboard", "Home");

			ViewBag.Message = HttpContextCacheHelpers.GetMessage();
		    ViewBag.Languages = new SelectList(ControllerHelper.GetLanguages(), "Value", "Text");

            return View();
		}

		[HttpPost]
		public ActionResult LogOn(FormCollection formCollection)
		{
			string login = formCollection["Login"];
			string password = CryptographyHelper.GetHashString(formCollection["Password"]).ToString();

            string language = formCollection["Language"];
            Session[Constants.AdminCultureInfoSessionConst] = new CultureInfo(language);

			Users users = _membership.LogOn(login, password);

			if (users ==  null)
				return RedirectToAction("Dashboard", "Home");

			HttpContextCacheHelpers.SetMessage("Falsche E-Mail Login oder Passwort. Bitte versuchen Sie es erneut.");

			return RedirectToAction("LogOn", "Users");
		}

		public ActionResult LogOff()
		{
			_membership.LogOff();

			System.Web.HttpContext.Current.Session.Remove(Constants.AdminCultureInfoSessionConst);
			System.Web.HttpContext.Current.Session.Clear();

			return RedirectToAction("LogOn", "Users");
		}

		[Authenticate]
		[Breadcrumb("List", 1)]
		public ActionResult List(UsersFilter filter, int page = 1)
		{
			filter.CultureInfo = new CultureInfo(Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName);
            filter.PageNumber = page;
			filter.PageSize = WebConfig.PageSize;

			filter.Users = _membership.GetUsers(filter);

			return View(filter);
		}

		[Authenticate]
		[Breadcrumb("View", 2)]
		public ActionResult Views() {
			_membership.InitUser();

			return View(_membership.Users);
		}

		[Authenticate]
		[Breadcrumb("Add", 3)]
		public ActionResult Add()
		{
			return View(new Users());
		}

		[Authenticate]
		[Breadcrumb("Edit", 4)]
		public ActionResult Edit(int id) {
			Users users = _membership.GetUser(id);

			return View(users);
		}

		[Authenticate]
		[AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
		public ActionResult Edit(Users users, FormCollection formCollection)
		{
			try
			{
				users = _membership.GetUser(users.Id);

				string oldPassword = CryptographyHelper.GetHashString(formCollection["OldPasswordTextBox"]).ToString();
				string newPassword = formCollection["NewPasswordTextBox"];
				string confirmPassword = formCollection["ConfirmPasswordTextBox"];

				if (oldPassword != users.Password || newPassword != confirmPassword)
				{
					TempData.Add(Constants.ConstIsError, true);
					TempData.Add(Constants.ConstMessages, ValidateResources.ValidData);

					return View(users);
				}

				users.Password = CryptographyHelper.GetHashString(newPassword).ToString();

				ManagerRepository.UsersRepository.Save(users);

				TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

				return RedirectToAction("Views", new { id = users.Id });
			}
			catch (Exception exception)
			{
				LoggerManager.LogFile.Error("UsersController. Action - Edit", exception);
				LoggerManager.LogEmail.Error("UsersController. Action - Edit", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.SaveError;

			return View(users);
		}
	}
}
