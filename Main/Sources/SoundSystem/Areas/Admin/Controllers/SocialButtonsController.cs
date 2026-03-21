using System;
using BizicoSoft.Solution.Web.Logger;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using Model.Filters;
using Model.Properties;
using SoundSystem.Areas.Admin.Common;
using SoundSystem.Areas.Admin.Controllers.Attributes;
using SoundSystem.Areas.Admin.Controllers.Helper;

namespace SoundSystem.Areas.Admin.Controllers
{
    [Authenticate]
    public class SocialButtonsController : BaseController
    {
        [Breadcrumb("List", 1)]
        public IActionResult List(SocialButtonsFilter filter)
        {
            filter.GetActiveButtons = false;
            filter.SocialButtons = ManagerRepository.SocialButtonsRepository.GetSocialButtons(filter);
            return View(filter);
        }

        [Breadcrumb("View", 2)]
        public IActionResult Views(int id)
        {
            SocialButtons socialButtons = ManagerRepository.SocialButtonsRepository.GetSocialButton(id);
            return View(socialButtons);
        }

        [Breadcrumb("Add", 3)]
        public IActionResult Add()
        {
            ViewBag.Status = new SelectList(ControllerHelper.GetStatusActiveEnum(ModelEnums.StatusActiveEnum.NotActive), "Value", "Text");
            return View(new SocialButtons());
        }

        [HttpPost]
        public IActionResult Add(SocialButtons socialButtons, IFormCollection formCollection)
        {
            socialButtons.IsActive = (formCollection["SocialStatusDropDownList"] == "1");
            socialButtons.Name = formCollection["SocialNameTextBox"]!;
            socialButtons.InnerHtml = formCollection["SocialInnerHtmlTextArea"]!;
            socialButtons.CreateDate = DateTime.Now;
            byte.TryParse(formCollection["SocialOrderTextBox"], out byte order);
            socialButtons.Order = order;

            try
            {
                ManagerRepository.SocialButtonsRepository.Save(socialButtons);
                TempData[Constants.ConstMessages] = ValidateResources.SuccessMessage;
                return RedirectToAction("Views", new { id = socialButtons.Id });
            }
            catch (Exception exception)
            {
                LoggerManager.LogFile.Error("SocialButtonsController. Action - Add", exception);
                LoggerManager.LogEmail.Error("SocialButtonsController. Action - Add", exception);
            }

            ViewBag.IsError = true;
            ViewBag.Message = ValidateResources.SaveError;
            return View(socialButtons);
        }

        [Breadcrumb("Edit", 4)]
        public IActionResult Edit(int id)
        {
            SocialButtons socialButtons = ManagerRepository.SocialButtonsRepository.GetSocialButton(id);
            ViewBag.Status = new SelectList(ControllerHelper.GetStatusActiveEnum(socialButtons.ActiveEnum), "Value", "Text", (byte)socialButtons.ActiveEnum);
            return View(socialButtons);
        }

        [HttpPost]
        public IActionResult Edit(SocialButtons socialButtons, IFormCollection formCollection)
        {
            try
            {
                socialButtons = ManagerRepository.SocialButtonsRepository.GetSocialButton(socialButtons.Id);
                socialButtons.IsActive = (formCollection["SocialStatusDropDownList"] == "1");
                socialButtons.Name = formCollection["SocialNameTextBox"]!;
                socialButtons.InnerHtml = formCollection["SocialInnerHtmlTextArea"]!;
                byte.TryParse(formCollection["SocialOrderTextBox"], out byte order);
                socialButtons.Order = order;

                ManagerRepository.SocialButtonsRepository.Save(socialButtons);
                TempData[Constants.ConstMessages] = ValidateResources.SuccessMessage;
                return RedirectToAction("Views", new { id = socialButtons.Id });
            }
            catch (Exception exception)
            {
                LoggerManager.LogFile.Error("SocialButtonsController. Action - Edit", exception);
                LoggerManager.LogEmail.Error("SocialButtonsController. Action - Edit", exception);
            }

            ViewBag.IsError = true;
            ViewBag.Message = ValidateResources.SaveError;
            return View(socialButtons);
        }

        public IActionResult Delete(int id)
        {
            try
            {
                ManagerRepository.SocialButtonsRepository.Remove(id);
                TempData[Constants.ConstMessages] = ValidateResources.DeleteMessage;
                return RedirectToAction("List");
            }
            catch (Exception exception)
            {
                LoggerManager.LogFile.Error("SocialButtonsController. Action - Delete", exception);
                LoggerManager.LogEmail.Error("SocialButtonsController. Action - Delete", exception);
            }

            ViewBag.IsError = true;
            ViewBag.Message = ValidateResources.DeleteError;
            return RedirectToAction("Views", new { id });
        }
    }
}
