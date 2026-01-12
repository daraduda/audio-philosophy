using System;
using System.Web.Mvc;

using BizicoSoft.Solution.Web.Logger;

using Model;
using Model.Filters;
using Model.Properties;
using SoundSystem.Areas.Admin.Common;
using SoundSystem.Areas.Admin.Controllers.Attributes;
using SoundSystem.Areas.Admin.Controllers.Helper;

namespace SoundSystem.Areas.Admin.Controllers {
	[Authenticate]
	public class SocialButtonsController : BaseController {

		[Breadcrumb("List", 1)]
		public ActionResult List(SocialButtonsFilter filter) {
			
			filter.GetActiveButtons = false;
			filter.SocialButtons = ManagerRepository.SocialButtonsRepository.GetSocialButtons(filter);

			return View(filter);
		}

		[Breadcrumb("View", 2)]
		public ActionResult Views(int id) {
			SocialButtons socialButtons = ManagerRepository.SocialButtonsRepository.GetSocialButton(id);

			return View(socialButtons);
		}

		[Breadcrumb("Add", 3)]
		public ActionResult Add() {
			ViewBag.Status = new SelectList(ControllerHelper.GetStatusActiveEnum(ModelEnums.StatusActiveEnum.NotActive), "Value", "Text");

			return View(new SocialButtons());
		}

		[AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
		public ActionResult Add(SocialButtons socialButtons, FormCollection formCollection) {
			socialButtons.IsActive = (formCollection["SocialStatusDropDownList"] == "1");
			socialButtons.Name = formCollection["SocialNameTextBox"];
			socialButtons.InnerHtml = formCollection["SocialInnerHtmlTextArea"];
			socialButtons.CreateDate = DateTime.Now;
			byte order = 0;
			byte.TryParse(formCollection["SocialOrderTextBox"], out order);
			socialButtons.Order = order;

			try {
				ManagerRepository.SocialButtonsRepository.Save(socialButtons);

				TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

				return RedirectToAction("Views", new { id = socialButtons.Id });
			} catch (Exception exception) {
				LoggerManager.LogFile.Error("SocialButtonsController. Action - Add", exception);
				LoggerManager.LogEmail.Error("SocialButtonsController. Action - Add", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.SaveError;

			return View(socialButtons);
		}

		[Breadcrumb("Edit", 4)]
		public ActionResult Edit(int id) {
			SocialButtons socialButtons = ManagerRepository.SocialButtonsRepository.GetSocialButton(id);
			
			ViewBag.Status = new SelectList(ControllerHelper.GetStatusActiveEnum(socialButtons.ActiveEnum), "Value", "Text", (byte) socialButtons.ActiveEnum);

			return View(socialButtons);
		}

		[AcceptVerbs(HttpVerbs.Post), ValidateInput(false)]
		public ActionResult Edit(SocialButtons socialButtons, FormCollection formCollection) {
			try {
				socialButtons = ManagerRepository.SocialButtonsRepository.GetSocialButton(socialButtons.Id);

				socialButtons.IsActive = (formCollection["SocialStatusDropDownList"] == "1");
				socialButtons.Name = formCollection["SocialNameTextBox"];
				socialButtons.InnerHtml = formCollection["SocialInnerHtmlTextArea"];
				byte order = 0;
				byte.TryParse(formCollection["SocialOrderTextBox"], out order);
				socialButtons.Order = order;

				ManagerRepository.SocialButtonsRepository.Save(socialButtons);

				TempData.Add(Constants.ConstMessages, ValidateResources.SuccessMessage);

				return RedirectToAction("Views", new { id = socialButtons.Id });
			} catch (Exception exception) {
				LoggerManager.LogFile.Error("SocialButtonsController. Action - Edit", exception);
				LoggerManager.LogEmail.Error("SocialButtonsController. Action - Edit", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.SaveError;

			return View(socialButtons);
		}

		public ActionResult Delete(int id) {
			try {
				ManagerRepository.SocialButtonsRepository.Remove(id);

				TempData.Add(Constants.ConstMessages, ValidateResources.DeleteMessage);

				return RedirectToAction("List");
			} catch (Exception exception) {
				LoggerManager.LogFile.Error("SocialButtonsController. Action - Delete", exception);
				LoggerManager.LogEmail.Error("SocialButtonsController. Action - Delete", exception);
			}

			ViewBag.IsError = true;
			ViewBag.Message = ValidateResources.DeleteError;

			return RedirectToAction("Views", new { id });
		}
	}
}
