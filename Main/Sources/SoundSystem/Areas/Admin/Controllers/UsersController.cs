using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Admin.Controllers.Utils;
using BizicoSoft.Solution.Web.Logger;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using Model.Filters;
using Model.Properties;
using SoundSystem.Areas.Admin.Common;
using SoundSystem.Areas.Admin.Controllers.Attributes;
using SoundSystem.Areas.Admin.Controllers.Helper;
using HttpContextCacheHelpers = SoundSystem.Areas.Admin.Helpers.HttpContextCacheHelpers;
using CryptographyHelper = SoundSystem.Areas.Admin.Controllers.Helper.CryptographyHelper;

namespace SoundSystem.Areas.Admin.Controllers
{
    public class UsersController : BaseController
    {
        public async Task<IActionResult> LogOn()
        {
            if (_membership.InitUser() && _membership.Users != null)
            {
                // Re-establish ASP.NET Core cookie auth so UseAuthorization() passes on Blazor pages.
                if (!(HttpContext.User.Identity?.IsAuthenticated ?? false))
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, _membership.Users.Id.ToString()),
                        new Claim(ClaimTypes.Name, _membership.Users.Login ?? string.Empty),
                    };
                    var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "CookieAuthentication"));
                    await HttpContext.SignInAsync("CookieAuthentication", principal);
                }
                return RedirectToAction("Dashboard", "Home");
            }

            ViewBag.Message = HttpContextCacheHelpers.GetMessage();
            ViewBag.Languages = new SelectList(ControllerHelper.GetLanguages(), "Value", "Text");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LogOn(IFormCollection formCollection)
        {
            string login = formCollection["Login"]!;
            string password = CryptographyHelper.GetHashString(formCollection["Password"]!).ToString();
            string language = formCollection["Language"]!;
            HttpContext.Session.SetString(Constants.AdminCultureInfoSessionConst, language);
            Users? users = _membership.LogOn(login, password);

            if (users != null)
            {
                // Establish ASP.NET Core auth identity so UseAuthorization() lets Blazor pages through.
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, users.Id.ToString()),
                    new Claim(ClaimTypes.Name, users.Login ?? string.Empty),
                };
                var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "CookieAuthentication"));
                await HttpContext.SignInAsync("CookieAuthentication", principal);
                return Redirect("/blazor-admin/dashboard");
            }

            HttpContextCacheHelpers.SetMessage("Falsche E-Mail Login oder Passwort. Bitte versuchen Sie es erneut.");
            return RedirectToAction("LogOn", "Users");
        }

        public async Task<IActionResult> LogOff()
        {
            _membership.LogOff();
            await HttpContext.SignOutAsync("CookieAuthentication");
            HttpContext.Session.Remove(Constants.AdminCultureInfoSessionConst);
            HttpContext.Session.Clear();
            return RedirectToAction("LogOn", "Users");
        }

        [Authenticate]
        [Breadcrumb("List", 1)]
        public IActionResult List(UsersFilter filter, int page = 1)
        {
            filter.CultureInfo = new CultureInfo(Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName);
            filter.PageNumber = page;
            filter.PageSize = WebConfig.PageSize;
            filter.Users = _membership.GetUsers(filter);
            return View(filter);
        }

        [Authenticate]
        [Breadcrumb("View", 2)]
        public IActionResult Views()
        {
            _membership.InitUser();
            return View(_membership.Users);
        }

        [Authenticate]
        [Breadcrumb("Add", 3)]
        public IActionResult Add()
        {
            return View(new Users());
        }

        [Authenticate]
        [Breadcrumb("Edit", 4)]
        public IActionResult Edit(int id)
        {
            Users? users = _membership.GetUser(id);
            return View(users);
        }

        [Authenticate]
        [HttpPost]
        public IActionResult Edit(Users users, IFormCollection formCollection)
        {
            try
            {
                users = _membership.GetUser(users.Id)!;
                string oldPassword = CryptographyHelper.GetHashString(formCollection["OldPasswordTextBox"]!).ToString();
                string newPassword = formCollection["NewPasswordTextBox"]!;
                string confirmPassword = formCollection["ConfirmPasswordTextBox"]!;

                if (oldPassword != users.Password || newPassword != confirmPassword)
                {
                    TempData[Constants.ConstIsError] = true;
                    TempData[Constants.ConstMessages] = ValidateResources.ValidData;
                    return View(users);
                }

                users.Password = CryptographyHelper.GetHashString(newPassword).ToString();
                ManagerRepository.UsersRepository.Save(users);

                TempData[Constants.ConstMessages] = ValidateResources.SuccessMessage;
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
